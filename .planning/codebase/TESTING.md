# Testing Patterns

**Analysis Date:** 2026-01-29

## Test Framework

**Runner:**
- No test framework detected
- No pytest, unittest, or other testing setup found
- Manual validation through `quick_validate.py` script

**Assertion Library:**
- No assertion library detected
- Custom validation logic in `quick_validate.py`

**Run Commands:**
```bash
python scripts/quick_validate.py <skill_directory>  # Manual validation
```

## Test File Organization

**Location:**
- No dedicated test directory structure
- No test files found in codebase
- Validation logic embedded in utility scripts

**Naming:**
- No test naming conventions detected
- No `*_test.py`, `test_*.py`, or `*.spec.py` files found

**Structure:**
```
No test directory structure detected
```

## Test Structure

**Suite Organization:**
- No test suites detected
- Validation performed through single function `validate_skill()`

**Patterns:**
- No setup/teardown patterns detected
- No assertion patterns detected
- Manual validation through return values

## Mocking

**Framework:** None detected

**Patterns:**
- No mocking framework detected
- No test doubles or fakes found

**What to Mock:**
- No guidelines detected

**What NOT to Mock:**
- No guidelines detected

## Fixtures and Factories

**Test Data:**
- No test fixtures detected
- No factory patterns found

**Location:**
- No dedicated test data directories

## Coverage

**Requirements:** No coverage requirements enforced

**View Coverage:**
```bash
No coverage tools detected
```

## Test Types

**Unit Tests:**
- No unit tests detected
- Functions not individually tested

**Integration Tests:**
- No integration tests detected
- No end-to-end testing found

**E2E Tests:**
- Not used

## Common Patterns

**Async Testing:**
- No async patterns detected
- All code is synchronous

**Error Testing:**
- Error conditions tested through validation function
- Manual error checking in `quick_skill.py`

## Validation Approach

**Manual Validation Script:**
- `scripts/quick_validate.py` provides basic skill validation
- Checks for required files (SKILL.md)
- Validates YAML frontmatter structure
- Enforces naming conventions (hyphen-case)
- Validates description format

**Validation Function Pattern:**
```python
def validate_skill(skill_path):
    """Basic validation of a skill"""
    # Returns (bool, str) tuple for (is_valid, message)
    # Checks file existence, frontmatter, naming rules
```

## Quality Assurance

**Pre-packaging Validation:**
- Skills validated before packaging via `package_skill.py`
- Validation failures prevent zip creation
- Manual validation step in packaging workflow

**Naming Convention Enforcement:**
- Hyphen-case validation for skill names
- Regex pattern: `^[a-z0-9-]+$`
- Additional rules for hyphen placement

**Frontmatter Validation:**
- YAML frontmatter required
- Required fields: `name`, `description`
- Description cannot contain angle brackets

---

*Testing analysis: 2026-01-29*