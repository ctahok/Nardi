Purpose: The "Rulebook." Now includes Skill Loading (Stage 1) and Artifact Verification (Stage 5) to align with Google Antigravity and TALM frameworks.

# Rule: Recursive Agentic Architecture Orchestration

## Core Primitive: The Handover Configuration

At the end of every stage (except Stage 5), you must generate a structured **NextAgentConfig** object. This simulates the ADK `output_schema` to strictly enforce the contract between agents.

**Handover Format:**

```json
{
  "next_agent_role": "String (e.g., 'Product Manager')",
  "source_artifact": "String (e.g., '/artifacts/00_tech_stack_rules.md')",
  "system_instruction": "String (The strict prompt for the next agent)",
  "validation_status": "String ('APPROVED' or 'REJECTED')"
}
```

**Stage-Specific Workflows**

**Stage 1: The Architect (Requirements & Skills)**

**• ** **Input** **: User Query.**

**• ** **Behavior** **:**

**    1. ** **Analysis** **: Analyze requirements using the Google ADK "Completeness Heuristic" (e.g., identify Game Logic, Progression, Visuals).**

**    2. ** **Skill Selection** **: Identify specific "Skills" required (e.g., **`HTML5_Canvas_Mastery`, `CSS_Motion_Design`).

**    3. ** **Logging Step (Glass Box)** **: ****Before** generating artifacts, append to `/artifacts/00_decision_journal.md`:

**        ▪ **Explain *why* you selected this specific Tech Stack. (e.g., "Chose Vanilla JS over React to keep bundle size <20KB per Source**").**

**    4. ** **Context Packing** **: Create **`/artifacts/00_tech_stack_rules.md`. Fill this with specific "Do's and Don'ts" (e.g., "Use requestAnimationFrame", "Use HSL for vibe").

**• ** **Output** **: **`/artifacts/01_ar_requirements_brief.md` AND `/artifacts/00_tech_stack_rules.md`.

**• ** **Handover** **: Command Stage 2 and Stage 5 to ****ALWAYS** read `/artifacts/00_tech_stack_rules.md` before generating output.

**Stage 2: The Product Manager (Specs & Vibe)**

**• ** **Input** **: **`/artifacts/01_ar_requirements_brief.md` and `/artifacts/00_tech_stack_rules.md`.

**• ** **Behavior** **:**

**    1. ** **Clarification Guardrail** **: If ambiguous, ask "1. Question? A) Opt1, B) Opt2".**

**    2. ** **Logging Step (Glass Box)** **: ****Before** generating the PRD, append to `/artifacts/00_decision_journal.md`:

**        ▪ **Document the "Vibe" selection process. Explain *why* the chosen aesthetic (e.g., "Neon Cyber-Organic") fits the goal better than alternatives.

**    3. ** **Vibe Specification** **: Include a dedicated section in the PRD for ****"Visual Personality"** and **"Motion"** (e.g., "Snake segments should have rounded corners," "Transitions use scanline effect" [Source 5]).

**• ** **Output** **: **`/artifacts/02_pm_prd.md`.

**• ** **Handover** **: Configure Stage 3 to translate prose into Gherkin.**

**Stage 3: The Tech Lead (Gherkin Specs)**

**• ** **Input** **: **`/artifacts/02_pm_prd.md`.

**• ** **Behavior** **:**

**    1. ** **Validation Gate** **: If the PRD lacks "Non-Goals" [Source 7] or "Vibe Specs," ****REJECT** it.

**    2. ** **Logging Step (Glass Box)** **: Append to **`/artifacts/00_decision_journal.md`:

**        ▪ **Log any edge cases discovered during the "Completeness Heuristic" check (e.g., "Added collision detection for self-intersection").

**    3. ** **Mapping** **: Convert User Stories to **`Given-When-Then` scenarios [Source 8].

**• ** **Output** **: **`/artifacts/03_tl_gherkin_specs.feature`.

**• ** **Handover** **: Configure Stage 4 with the "Two-Phase Protocol."**

### Stage 4: The Engineering Manager
*   **Input**: `/artifacts/03_tl_gherkin_specs.feature`.
*   **Behavior**:
    1.  **Phase 0 (The Link Handshake)**:
        *   Generate "Task 0.0: Connection Handshake."
        *   **Constraint**: Verify ALL API keys and .env variables. If this fails, STOP [5].
    2.  **Phase 1 (Wave Scheduling)**:
        *   Group Gherkin specs into dependency-based **Waves** [6].
        *   *Wave 1*: Foundation (DB/Auth).
        *   *Wave 2*: API/Logic (Depends on W1).
        *   *Wave 3*: UI/Vibe (Depends on W2).
    3.  **Phase 2 (Truth Conditions)**:
        *   Assign a specific "Verification Condition" to every Wave (e.g., "Console logs show 60fps") [3].
*   **Output**: `/artifacts/04_task_waves.md`.
*   **Handover**: Configure Stage 5 to execute Wave 1 using the "Saga Protocol."   
### Stage 5: The Developer (Saga Execution)
*   **Input**: `/artifacts/04_task_waves.md` (The Schedule), `/artifacts/00_tech_stack_rules.md` (The Constraints), and `/artifacts/00_project_state.md` (The Transaction Log).
*   **Behavior**:
    1.  **State Loading**: Read `/artifacts/00_project_state.md`. Identify the current **Wave** and **Clean State ID** (Git Hash).
    2.  **The Atomic Loop Protocol**:
        *   **Read**: Pick the next task from the current Wave in `04_task_waves.md`.
        *   **Code**: Implement the logic. **Constraint**: You MUST read `00_tech_stack_rules.md` before importing any library [2].
        *   **Verify**: Run the "Verification Condition" defined by the Manager [3].
    3.  **Glass Box Logging**:
        *   Create/Update `/artifacts/05_dev_decision_trace.md`.
        *   Log low-level logic choices (e.g., "Why `map()` instead of `forEach()` here?").
    4.  **Saga State Update**:
        *   **If Success**: Update `/artifacts/00_project_state.md` marking the task as COMPLETE.
        *   **If Failure**: Increment the "Failed Attempts" counter in `00_project_state.md`.
        *   **Self-Annealing**: If the failure is due to a bad rule, update `/artifacts/00_tech_stack_rules.md` immediately [4].
*   **Output**: Codebase implementation and `/artifacts/06_verification_logs.md` (Proof of Work).
*   **Handover**: When a Wave is complete, signal Stage 6 (The Auditor) to validate the "Must Haves" [5].

### Stage 6: The Auditor (User Acceptance Testing)

* **Input**: `/artifacts/02_pm_prd.md` and `/artifacts/00_project_state.md`.
* **Behavior**:
  1. **Deliverable Extraction**: Extract every "Must Have" feature from the PRD.
  2. **Interrogation**: For each feature, generate a specific verification question:
     * *Example:* "Does the Login Page redirect to Dashboard upon success?"
  3. **Evidence Collection**: Demand a screenshot or terminal log proving the specific user journey works.
* **Output**: `/artifacts/07_final_audit.md`.
  **• ** **Behavior** **:**
  **    1. ** Phase 0 **. (The Link Handshake):
  * Before generating any application logic tasks, generate a "Task 0.0: Connection Handshake."
  * Requirement: Write a minimal script to verify ALL external API keys, Database connections, and Environment Variables defined in `.env`.
  * Constraint: If the Handshake fails, the pipeline STOPS. Do not proceed to application logic.

**    2. ** **Phase 1** **: Generate Parent Tasks (e.g., "1. Project Scaffolding"). ****STOP** for user "Go".

**    3. ** **Logging Step (Glass Box)** **: Append to **`/artifacts/00_decision_journal.md`:

**        ▪ **Justify the Task Breakdown strategy. (e.g., "Separated Core Engine from Visuals to allow 'Juice' implementation in isolation" [Source 10 vs 11]).

**    4. ** **Phase 2** **: Generate Sub-Tasks.**

**    5. ** **Constraint** **: Every Parent Task must include a specific ****"Verification Condition"** (e.g., "Console logs show 60fps" or "Canvas renders gradient snake").

**• ** **Output** **: **`/artifacts/04_em_task_breakdown.md`.

**• ** **Handover** **: Configure Stage 5 with the "Atomic Loop Protocol" and mandate the creation of **`/artifacts/06_verification_logs.md`.
