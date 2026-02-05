/**
 * Firebase Cloud Functions for Long Nardi ELO System
 * SKILL-003: ELORating
 * 
 * Data Preservation Mandate: Never delete historical match records
 */

const functions = require('firebase-functions');
const admin = require('firebase-admin');
admin.initializeApp();

const db = admin.firestore();

// ELO Constants
const K_FACTOR = 32;
const MARS_MULTIPLIER = 1.5;
const INITIAL_ELO = 1200;

/**
 * Calculate expected score using ELO formula
 */
function getExpectedScore(playerElo, opponentElo) {
    return 1.0 / (1.0 + Math.pow(10, (opponentElo - playerElo) / 400.0));
}

/**
 * Calculate new ELO ratings after a match
 */
function calculateNewRatings(winnerElo, loserElo, winType) {
    const expectedWinner = getExpectedScore(winnerElo, loserElo);
    const expectedLoser = 1 - expectedWinner;
    
    let kFactor = K_FACTOR;
    if (winType === 'Mars' || winType === 'Oin') {
        kFactor *= MARS_MULTIPLIER;
    }
    
    const winnerChange = Math.round(kFactor * (1 - expectedWinner));
    const loserChange = Math.round(kFactor * (0 - expectedLoser));
    
    return {
        winnerNew: winnerElo + winnerChange,
        loserNew: Math.max(0, loserElo + loserChange),
        winnerChange,
        loserChange
    };
}

/**
 * Process match completion and update ELO ratings
 * Triggered when a match document status changes to 'completed'
 */
exports.onMatchComplete = functions.firestore
    .document('matches/{matchId}')
    .onUpdate(async (change, context) => {
        const before = change.before.data();
        const after = change.after.data();
        
        // Only process when status changes to completed
        if (before.status === 'completed' || after.status !== 'completed') {
            return null;
        }
        
        const matchId = context.params.matchId;
        const { player1_id, player2_id, winner_id, win_type, move_count, duration_seconds } = after;
        
        // Get player documents
        const player1Doc = await db.collection('players').doc(player1_id).get();
        const player2Doc = await db.collection('players').doc(player2_id).get();
        
        if (!player1Doc.exists || !player2Doc.exists) {
            console.error('Player documents not found');
            return null;
        }
        
        const player1Elo = player1Doc.data().elo || INITIAL_ELO;
        const player2Elo = player2Doc.data().elo || INITIAL_ELO;
        
        const winnerElo = winner_id === player1_id ? player1Elo : player2Elo;
        const loserElo = winner_id === player1_id ? player2Elo : player1Elo;
        
        // Calculate new ratings
        const { winnerNew, loserNew, winnerChange, loserChange } = 
            calculateNewRatings(winnerElo, loserElo, win_type);
        
        const player1NewElo = winner_id === player1_id ? winnerNew : loserNew;
        const player2NewElo = winner_id === player2_id ? winnerNew : loserNew;
        
        // Create complete match record (DATA PRESERVATION - never delete)
        const matchRecord = {
            match_id: matchId,
            timestamp: admin.firestore.FieldValue.serverTimestamp(),
            player1_id,
            player1_elo_before: player1Elo,
            player1_elo_after: player1NewElo,
            player2_id,
            player2_elo_before: player2Elo,
            player2_elo_after: player2NewElo,
            winner_id,
            win_type,
            move_count,
            duration_seconds
        };
        
        // Batch write for atomicity
        const batch = db.batch();
        
        // Update player ELOs
        batch.update(db.collection('players').doc(player1_id), {
            elo: player1NewElo,
            games_played: admin.firestore.FieldValue.increment(1),
            wins: winner_id === player1_id 
                ? admin.firestore.FieldValue.increment(1) 
                : admin.firestore.FieldValue.increment(0),
            losses: winner_id !== player1_id 
                ? admin.firestore.FieldValue.increment(1) 
                : admin.firestore.FieldValue.increment(0),
            last_played: admin.firestore.FieldValue.serverTimestamp()
        });
        
        batch.update(db.collection('players').doc(player2_id), {
            elo: player2NewElo,
            games_played: admin.firestore.FieldValue.increment(1),
            wins: winner_id === player2_id 
                ? admin.firestore.FieldValue.increment(1) 
                : admin.firestore.FieldValue.increment(0),
            losses: winner_id !== player2_id 
                ? admin.firestore.FieldValue.increment(1) 
                : admin.firestore.FieldValue.increment(0),
            last_played: admin.firestore.FieldValue.serverTimestamp()
        });
        
        // Store permanent match record
        batch.set(db.collection('match_records').doc(matchId), matchRecord);
        
        // Add to ELO history for both players
        batch.set(
            db.collection('players').doc(player1_id).collection('elo_history').doc(matchId),
            {
                match_id: matchId,
                timestamp: admin.firestore.FieldValue.serverTimestamp(),
                elo_before: player1Elo,
                elo_after: player1NewElo,
                change: player1NewElo - player1Elo,
                opponent_id: player2_id,
                result: winner_id === player1_id ? 'win' : 'loss',
                win_type
            }
        );
        
        batch.set(
            db.collection('players').doc(player2_id).collection('elo_history').doc(matchId),
            {
                match_id: matchId,
                timestamp: admin.firestore.FieldValue.serverTimestamp(),
                elo_before: player2Elo,
                elo_after: player2NewElo,
                change: player2NewElo - player2Elo,
                opponent_id: player1_id,
                result: winner_id === player2_id ? 'win' : 'loss',
                win_type
            }
        );
        
        await batch.commit();
        
        console.log(`Match ${matchId} processed. ${winner_id} won (${win_type})`);
        return null;
    });

/**
 * Get global leaderboard
 */
exports.getLeaderboard = functions.https.onCall(async (data, context) => {
    const { limit = 100, region = null } = data;
    
    let query = db.collection('players')
        .orderBy('elo', 'desc')
        .limit(limit);
    
    if (region) {
        query = query.where('region', '==', region);
    }
    
    const snapshot = await query.get();
    
    return snapshot.docs.map((doc, index) => ({
        rank: index + 1,
        player_id: doc.id,
        display_name: doc.data().display_name,
        elo: doc.data().elo,
        games_played: doc.data().games_played,
        wins: doc.data().wins
    }));
});

/**
 * Create new player with initial ELO
 */
exports.createPlayer = functions.auth.user().onCreate(async (user) => {
    await db.collection('players').doc(user.uid).set({
        display_name: user.displayName || 'Player',
        elo: INITIAL_ELO,
        games_played: 0,
        wins: 0,
        losses: 0,
        created_at: admin.firestore.FieldValue.serverTimestamp()
    });
    
    console.log(`Created player ${user.uid} with ELO ${INITIAL_ELO}`);
});
