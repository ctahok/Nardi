# Coding Conventions

**Analysis Date:** 2026-01-29

## Naming Patterns

**Files:**
- Python scripts: snake_case with `.py` extension (e.g., `init_skill.py`, `package_skill.py`)
- Executable scripts use shebang `#!/usr/bin/env python3`
- Markdown files: UPPERCASE with underscores (e.g., `SKILL.md`)

**Functions:**
- snake_case for function names (e.g., `title_case_skill_name`, `validate_skill`)
- Descriptive names that indicate purpose and action
- Private/Helper functions: snake_case, no underscore prefix convention observed

**Variables:**
- snake_case for local variables (e.g., `skill_name`, `skill_path`, `output_dir`)
- CONSTANTS: UPPER_SNAKE_CASE for module-level constants (e.g., `SKILL_TEMPLATE`, `EXAMPLE_SCRIPT`)
- Clear, descriptive names

**Types:**
- Type hints not used in current codebase
- Pathlib.Path used for file system operations
- Standard Python types (str, bool, etc.)

## Code Style

**Formatting:**
- No explicit formatting configuration detected
- 4-space indentation observed
- Line length appears to be under ~120 characters
- Consistent spacing around operators

**Linting:**
- No linting configuration files detected (.flake8, .pylintrc, etc.)
- No automated linting setup observed

## Import Organization

**Order:**
1. Standard library imports (`import sys`, `import os`, `import re`)
2. Third-party imports (`import zipfile`)
3. Local imports (`from quick_validate import validate_skill`)

**Path Aliases:**
- No path aliases detected
- Uses relative imports for local modules

## Error Handling

**Patterns:**
- Functions return tuples: `(result, error_message)` for validation functions
- Exception handling with try/except blocks
- Print statements for error reporting with emoji indicators (❌, ✅)
- Early returns on error conditions
- Graceful degradation with fallback values

**Example from codebase:**
```python
try:
    skill_dir.mkdir(parents=True, exist_ok=False)
    print(f"✅ Created skill directory: {skill_dir}")
except Exception as e:
    print(f"❌ Error creating directory: {e}")
    return None
```

## Logging

**Framework:** Print statements with emoji indicators

**Patterns:**
- Success: `✅ [message]`
- Error: `❌ Error: [message]`
- Information: No specific emoji, plain text
- Progress: `🔍 [message]`, `🚀 [message]`, `📦 [message]`

## Comments

**When to Comment:**
- Module-level docstrings with usage examples
- Function docstrings describing purpose and return values
- Inline comments for complex logic or temporary placeholders
- TODO comments for future improvements

**JSDoc/TSDoc:**
- Python-style docstrings used for functions
- Triple-quoted strings with description and usage patterns
- Args and Returns documented in some functions

## Function Design

**Size:** Functions are relatively small (15-40 lines typically)

**Parameters:**
- Required positional parameters first
- Optional parameters with default values last
- Type hints not used but parameter purposes clear from names

**Return Values:**
- Validation functions: `(bool, str)` tuple
- Success functions: Path objects or None on error
- Consistent return patterns across similar functions

## Module Design

**Exports:**
- No explicit `__all__` declarations
- Functions available through module import
- Main execution protected with `if __name__ == "__main__":`

**Barrel Files:** Not used in this codebase

---

*Convention analysis: 2026-01-29*