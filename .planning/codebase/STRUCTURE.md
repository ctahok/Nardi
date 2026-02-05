# Codebase Structure

**Analysis Date:** 2026-01-29

## Directory Layout

```
[mnt/c/TFS/RSDC_Nardi]/
├── .planning/           # Analysis and planning outputs
│   └── codebase/        # Codebase analysis documents
├── scripts/             # Utility scripts for skill management
├── LICENSE.txt          # License terms
├── README.md            # Framework documentation
├── SKILL.md             # Skill creation guide
├── agent-orchestration.md # Agent workflow rules
├── process-task-list.md  # Development execution protocol
└── system_prompt.md     # Core system instructions
```

## Directory Purposes

**Root Directory:**
- Purpose: Core framework definitions and documentation
- Contains: System prompts, orchestration rules, protocols, and guides
- Key files: `system_prompt.md`, `agent-orchestration.md`, `process-task-list.md`

**scripts/:**
- Purpose: Utility scripts for skill lifecycle management
- Contains: Skill initialization, validation, and packaging tools
- Key files: `init_skill.py`, `package_skill.py`, `quick_validate.py`

**.planning/:**
- Purpose: Generated analysis and planning documents
- Contains: Codebase architecture and structure analysis
- Key files: `codebase/ARCHITECTURE.md`, `codebase/STRUCTURE.md`

## Key File Locations

**Entry Points:**
- `system_prompt.md`: Core system prompt and pipeline orchestration
- `agent-orchestration.md`: Detailed agent workflow and handover rules
- `SKILL.md`: Skill creation and management guide

**Configuration:**
- `process-task-list.md`: Development execution and error handling protocol
- `LICENSE.txt`: Legal terms and usage conditions

**Core Logic:**
- `scripts/`: Skill management utilities and validation tools
- `README.md`: Comprehensive framework documentation and examples

**Documentation:**
- `README.md`: Complete framework overview and usage examples
- `.planning/codebase/`: Generated architectural analysis documents

## Naming Conventions

**Files:**
- **System files**: `kebab-case.md` (e.g., `agent-orchestration.md`, `process-task-list.md`)
- **Configuration**: `UPPERCASE.md` for generated documents (e.g., `ARCHITECTURE.md`, `STRUCTURE.md`)
- **Scripts**: `snake_case.py` (e.g., `init_skill.py`, `package_skill.py`)
- **Documentation**: `README.md`, `LICENSE.txt` (standard conventions)

**Directories:**
- **Framework directories**: `kebab-case` (e.g., `.planning/`)
- **Utility directories**: `lowercase` (e.g., `scripts/`)
- **Generated directories**: `lowercase` with descriptive names (e.g., `codebase/`)

## Where to Add New Code

**New Framework Features:**
- Primary code: Root level (new `.md` files for new protocols)
- Utilities: `scripts/` directory for supporting tools

**New Agent Types:**
- Implementation: Add sections to `agent-orchestration.md`
- Configuration: Update `system_prompt.md` with new stage definitions

**New Protocol Enhancements:**
- Documentation: Create new `.md` files in root directory
- Integration: Update `agent-orchestration.md` and `process-task-list.md`

**Analysis and Planning:**
- Documents: `.planning/codebase/` directory
- Follow naming convention: `UPPERCASE.md`

## Special Directories

**.planning/:**
- Purpose: Generated analysis documents and planning outputs
- Generated: Yes (by GSD mapping commands)
- Committed: Yes (provides persistent architectural knowledge)

**scripts/:**
- Purpose: Executable utilities for skill lifecycle management
- Generated: No (hand-maintained utilities)
- Committed: Yes (essential framework functionality)

**Runtime Directories (Not in Repository):**
- `/artifacts/`: Runtime state and artifacts (created during execution)
- `/.tmp/`: Temporary workspace files (ephemeral, not committed)

---

*Structure analysis: 2026-01-29*