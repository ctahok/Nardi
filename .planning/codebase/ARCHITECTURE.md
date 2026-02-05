# Architecture

**Analysis Date:** 2026-01-29

## Pattern Overview

**Overall:** Recursive Pipeline Orchestrator with Saga Protocol

**Key Characteristics:**
- 6-stage recursive pipeline with specialized agent roles
- Transactional state management with rollback capabilities
- Glass Box Protocol for 100% traceability
- Wave-based parallelism with dependency scheduling
- Self-annealing rules system for error prevention

## Layers

**Framework Layer:**
- Purpose: Defines the orchestration rules and agent interactions
- Location: `system_prompt.md`, `agent-orchestration.md`, `process-task-list.md`
- Contains: Core protocol definitions, state management, error handling
- Depends on: None (foundational layer)
- Used by: All agent implementations

**Skill Management Layer:**
- Purpose: Provides extensible capability system for specialized domains
- Location: `SKILL.md`, `scripts/`
- Contains: Skill definition templates, creation/packaging utilities, validation
- Depends on: Framework Layer
- Used by: End users and agent implementations

**Artifact Layer:**
- Purpose: Persistent state and documentation storage
- Location: `/artifacts/` (runtime), `/.planning/codebase/` (analysis)
- Contains: Project state, decision journals, specifications, audit trails
- Depends on: Framework Layer
- Used by: All pipeline stages

**Execution Layer:**
- Purpose: Atomic code implementation and verification
- Location: Target project directories (runtime)
- Contains: Generated application code, test files, build artifacts
- Depends on: Artifact Layer and Skill Management Layer
- Used by: Stage 5 (Developer) and Stage 6 (Auditor)

## Data Flow

**Pipeline Initiation:**
1. User query triggers Stage 1 (Architect) via `system_prompt.md`
2. Architect analyzes requirements and selects skills via `agent-orchestration.md`
3. Tech stack rules generated in `/artifacts/00_tech_stack_rules.md`

**Specification Flow:**
1. Stage 2 (Product Manager) creates PRD in `/artifacts/02_pm_prd.md`
2. Stage 3 (Tech Lead) converts to Gherkin specs in `/artifacts/03_tl_gherkin_specs.feature`
3. Stage 4 (Engineering Manager) creates dependency waves in `/artifacts/04_task_waves.md`

**Execution Flow:**
1. Stage 5 (Developer) executes atomic tasks following `process-task-list.md`
2. State tracked in `/artifacts/00_project_state.md`
3. Decision trace logged in `/artifacts/05_dev_decision_trace.md`
4. Verification proofs created in `/artifacts/06_verification_logs.md`

**Validation Flow:**
1. Stage 6 (Auditor) validates against PRD requirements
2. Final audit generated in `/artifacts/07_final_audit.md`
3. Saga Protocol triggers rollback if verification fails

**State Management:**
- Persistent global state in `/artifacts/00_project_state.md`
- Decision journal in `/artifacts/00_decision_journal.md`
- Self-annealing updates to `/artifacts/00_tech_stack_rules.md`

## Key Abstractions

**Recursive Pipeline Orchestrator:**
- Purpose: Central coordinator managing the 6-stage pipeline
- Examples: `system_prompt.md`, `agent-orchestration.md`
- Pattern: State machine with transactional boundaries

**Saga Protocol:**
- Purpose: Transactional state management with rollback capabilities
- Examples: References in `system_prompt.md`, `process-task-list.md`
- Pattern: Compensating transactions with clean state checkpoints

**Wave Scheduling:**
- Purpose: Dependency-aware parallel task execution
- Examples: `/artifacts/04_task_waves.md` (runtime)
- Pattern: DAG-based task grouping with verification gates

**Glass Box Protocol:**
- Purpose: 100% traceability of all decisions and actions
- Examples: `/artifacts/00_decision_journal.md`, `/artifacts/05_dev_decision_trace.md`
- Pattern: Immutable audit trail with decision logging

**Skill Framework:**
- Purpose: Extensible capability system
- Examples: `SKILL.md`, `scripts/init_skill.py`, `scripts/package_skill.py`
- Pattern: Modular knowledge packaging with progressive disclosure

## Entry Points

**System Activation:**
- Location: `system_prompt.md`
- Triggers: User query with `@system_prompt.md` reference
- Responsibilities: Pipeline initialization, agent instantiation, state setup

**Skill Management:**
- Location: `SKILL.md`, `scripts/init_skill.py`
- Triggers: User requests to create new skills
- Responsibilities: Skill creation, validation, packaging

**Agent Orchestration:**
- Location: `agent-orchestration.md`
- Triggers: Handover between pipeline stages
- Responsibilities: Agent configuration, artifact validation, workflow control

**Execution Protocol:**
- Location: `process-task-list.md`
- Triggers: Stage 5 task execution
- Responsibilities: Atomic coding, verification, error recovery

## Error Handling

**Strategy:** Multi-tiered error recovery with localized fixes and global rollbacks

**Patterns:**
- **Localized Re-Reasoning:** Fix specific sub-tasks without restarting pipeline
- **Saga Rollback:** Revert entire wave on repeated failures
- **Self-Annealing:** Update tech stack rules to prevent future errors
- **Handshake Validation:** Verify all connections before execution

## Cross-Cutting Concerns

**Logging:** Comprehensive audit trail via Glass Box Protocol
**Validation:** Multi-stage artifact verification with rejection capability
**Authentication:** Environment variable validation via connection handshake
**State Persistence:** Global state management surviving context clears

---

*Architecture analysis: 2026-01-29*