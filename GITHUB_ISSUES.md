# Technical Debt GitHub Issues

This file contains the GitHub issues to be created for technical debt identified in the medicaid_eligibility repository.

## Summary

| Issue # | Title | Priority | Labels |
|---------|-------|----------|--------|
| 1 | Upgrade Ruby from 2.3 to modern version | High | `priority:high`, `security`, `infrastructure` |
| 2 | Update FPL data for 2022-2026 | High | `priority:high`, `data`, `accuracy-critical` |
| 3 | Add California state configuration for Medi-Cal rules | High | `priority:high`, `enhancement`, `state-config` |
| 4 | Update Application Year validation to accept 2022-2026 | High | `priority:high`, `bug`, `validation` |
| 5 | Implement California-specific income thresholds | Medium | `priority:medium`, `enhancement`, `state-config` |
| 6 | Add California expanded eligibility categories | Medium | `priority:medium`, `enhancement`, `state-config` |
| 7 | Update immigration status rules for California full-scope Medi-Cal | Medium | `priority:medium`, `enhancement`, `compliance` |
| 8 | Migrate from AngularJS 1.x to modern framework | Medium | `priority:medium`, `tech-debt`, `frontend` |
| 9 | Update test fixtures with current dates | Low | `priority:low`, `testing`, `maintenance` |
| 10 | Add integration tests for California rules | Low | `priority:low`, `testing`, `enhancement` |
| 11 | Update Docker base image from ruby:2.3 | Low | `priority:low`, `infrastructure`, `security` |
| 12 | Address TODO comments in vendor code | Low | `priority:low`, `tech-debt`, `maintenance` |

---

## High Priority Issues

### Issue 1: Upgrade Ruby from 2.3 to modern version

**Labels:** `priority:high`, `security`, `infrastructure`

**Description:**
The application currently uses Ruby 2.3 which reached End of Life (EOL) in March 2019. This poses significant security risks as the version no longer receives security patches.

**Current State:**
- Gemfile specifies: `ruby '~> 2.3.0'`
- Dockerfile uses: `FROM ruby:2.3`
- Rails version: 4.0 (also outdated)

**Impact:**
- Security vulnerabilities remain unpatched
- Incompatibility with modern gem versions
- Lack of performance improvements in newer Ruby versions
- Potential compliance issues for systems handling sensitive eligibility data

**Acceptance Criteria:**
- [ ] Upgrade to Ruby 3.x (preferably 3.2 or later)
- [ ] Update Rails to compatible version (Rails 7.x recommended)
- [ ] Update all gem dependencies to compatible versions
- [ ] Run full test suite and fix any compatibility issues
- [ ] Update Dockerfile with new Ruby base image
- [ ] Document any breaking changes and migration steps

**References:**
- [Ruby EOL Schedule](https://www.ruby-lang.org/en/downloads/branches/)
- [Ruby 2.3 EOL Announcement](https://www.ruby-lang.org/en/news/2019/03/31/support-of-ruby-2-3-has-ended/)

---

### Issue 2: Update FPL data for 2022-2026

**Labels:** `priority:high`, `data`, `accuracy-critical`

**Description:**
The Federal Poverty Level (FPL) data in `config/state_config.json` is outdated, only containing values through 2021. Accurate FPL data is critical for correct eligibility determinations.

**Current State:**
- FPL data available: 2013-2021
- Missing years: 2022, 2023, 2024, 2025, 2026

**Impact:**
- Incorrect eligibility determinations for current applications
- Applications using years 2022+ will fail validation or use incorrect thresholds
- Potential legal/compliance issues with incorrect eligibility calculations

**Acceptance Criteria:**
- [ ] Add FPL data for 2022 from HHS ASPE guidelines
- [ ] Add FPL data for 2023 from HHS ASPE guidelines
- [ ] Add FPL data for 2024 from HHS ASPE guidelines
- [ ] Add FPL data for 2025 from HHS ASPE guidelines
- [ ] Add FPL data for 2026 from HHS ASPE guidelines
- [ ] Update both `default` and state-specific (Alaska/Hawaii) FPL values
- [ ] Add corresponding test cases for new years
- [ ] Update `doc/FPL_INFO.md` with sources

**Data Source:**
- [HHS ASPE Poverty Guidelines](https://aspe.hhs.gov/poverty-guidelines)

---

### Issue 3: Add California state configuration for Medi-Cal rules

**Labels:** `priority:high`, `enhancement`, `state-config`

**Description:**
California (CA) is not currently configured in the state configuration file. California's Medi-Cal program has specific rules and thresholds that need to be implemented for proper eligibility determinations.

**Current State:**
- `config/state_config.json` contains only `default`, `AK` (Alaska), and `HI` (Hawaii) configurations
- No California-specific configuration exists
- Only reference to CA is in test fixtures for Foster Care State

**Impact:**
- Cannot process California Medi-Cal applications correctly
- California applicants may receive incorrect eligibility determinations
- Missing state-specific rules unique to California

**Acceptance Criteria:**
- [ ] Add "CA" configuration section to `config/state_config.json`
- [ ] Configure California-specific FPL values (same as continental US default)
- [ ] Configure California-specific eligibility thresholds
- [ ] Configure California-specific program options
- [ ] Add California-specific Medicaid expansion settings
- [ ] Document California Medi-Cal rule sources

---

### Issue 4: Update Application Year validation to accept current years (2022-2026)

**Labels:** `priority:high`, `bug`, `validation`

**Description:**
The Application Year input validation in `app/models/magi/income.rb` only accepts years 2013-2021, preventing applications from being processed for current years.

**Current State:**
```ruby
# app/models/magi/income.rb
input "Application Year", "From application", "Integer", [2013, 2014, 2015, 2016, 2017, 2018, 2019, 2020, 2021]
```

**Impact:**
- Applications with Application Year 2022 or later fail validation
- System cannot be used for current eligibility determinations
- Must be updated annually or use a range-based validation approach

**Acceptance Criteria:**
- [ ] Update allowed Application Year values to include 2022-2026
- [ ] Consider implementing a dynamic validation approach (e.g., current year ± N years)
- [ ] Ensure FPL data exists for all allowed years (dependent on Issue #2)
- [ ] Update `app/models/application_parser.rb` validation logic
- [ ] Update any related validation in application processing flow

---

## Medium Priority Issues

### Issue 5: Implement California-specific income thresholds

**Labels:** `priority:medium`, `enhancement`, `state-config`

**Description:**
California Medi-Cal has specific income thresholds that differ from the federal defaults for various eligibility categories.

**Current State:**
- No California-specific thresholds defined
- System uses default federal thresholds

**Acceptance Criteria:**
- [ ] Research current California Medi-Cal income thresholds
- [ ] Add California thresholds for:
  - Adult Group Category
  - Parent Caretaker Category
  - Pregnant Woman Category
  - Child Category
  - Optional Targeted Low Income Child
  - CHIP Targeted Low Income Child
- [ ] Document threshold sources and effective dates
- [ ] Add tests for California threshold calculations

---

### Issue 6: Add California expanded eligibility categories

**Labels:** `priority:medium`, `enhancement`, `state-config`

**Description:**
California Medi-Cal includes expanded eligibility categories that are not represented in the current system configuration.

**Categories to Add:**
- Working Disabled Program
- Aged & Disabled Federal Poverty Level Program
- Medicare Cost Sharing Program (QMB, SLMB, QI)
- Medi-Cal Access Program (MCAP) for pregnant women
- Breast and Cervical Cancer Treatment Program
- Medically Needy Program
- Minor Consent Services

**Acceptance Criteria:**
- [ ] Define eligibility rules for each expanded category
- [ ] Add category configurations to state_config.json
- [ ] Implement eligibility determination logic for new categories
- [ ] Add tests for each new eligibility category
- [ ] Document category requirements and sources

---

### Issue 7: Update immigration status rules for California full-scope Medi-Cal

**Labels:** `priority:medium`, `enhancement`, `compliance`

**Description:**
California has expanded Medi-Cal coverage to all income-eligible adults regardless of immigration status (as of January 2024). The system needs to reflect these updated immigration status rules for California.

**Current State:**
- Immigration status rules follow federal guidelines
- No California-specific immigration status exceptions

**Impact:**
- Incorrect eligibility determinations for California residents
- Non-compliance with California state law

**Acceptance Criteria:**
- [ ] Research California's expanded immigration coverage rules
- [ ] Update immigration status handling for CA configuration
- [ ] Add configuration for full-scope Medi-Cal eligibility regardless of immigration status
- [ ] Maintain federal rules for other states
- [ ] Add tests for California immigration status scenarios
- [ ] Document rule changes and effective dates

---

### Issue 8: Migrate from AngularJS 1.x to modern framework

**Labels:** `priority:medium`, `tech-debt`, `frontend`

**Description:**
The frontend uses AngularJS 1.0.8 which reached End of Life in December 2021. This poses security risks and limits future development capabilities.

**Current State:**
- `bower.json` specifies: `"angular": "~1.0.8"`
- Application uses AngularJS 1.x patterns throughout
- Dependencies include outdated angular packages:
  - angular-ui-utils: ~0.0.4
  - angular-dragon-drop: ~0.3.1
  - angular-cookies: ~1.0.8

**Impact:**
- Security vulnerabilities in EOL framework
- No access to modern Angular features and performance improvements
- Limited community support and resources
- Difficulty hiring developers familiar with legacy AngularJS

**Acceptance Criteria:**
- [ ] Evaluate migration options (Angular 15+, React, Vue.js)
- [ ] Create migration plan and timeline
- [ ] Migrate frontend components to chosen framework
- [ ] Update build tooling (replace Bower with npm/yarn)
- [ ] Ensure feature parity with existing application
- [ ] Update tests for new frontend framework

**Alternatives:**
1. Angular (v15+) - Natural migration path but significant rewrite
2. React - Popular choice, extensive ecosystem
3. Vue.js - Easier learning curve, good migration tools

---

## Lower Priority Issues

### Issue 9: Update test fixtures with current dates

**Labels:** `priority:low`, `testing`, `maintenance`

**Description:**
Test fixtures use outdated Application Years (2014-2016), which may mask validation issues and don't reflect current usage patterns.

**Affected Files:**
- `test/fixtures/disabled_person.json` - Application Year: 2015
- `test/fixtures/3_generation_family.json` - Application Year: 2016
- `test/fixtures/pregnant_fostercare_woman.json` - Application Year: 2014
- `test/fixtures/previously_denied.json` - Application Year: 2015
- `test/fixtures/two_person_household_one_requesting_insurance.json` - Application Year: 2015
- `test/fixtures/single_mom.json` - Application Year: 2015
- `test/fixtures/4_person_family.json` - Application Year: 2015
- `test/fixtures/family_with_new_kid.json` - Application Year: 2015
- `test/fixtures/invalid/*.json` - Application Year: 2015
- `test/fixtures/rule_fixtures/income.rb` - Application Year: 2015

**Acceptance Criteria:**
- [ ] Update all fixture Application Years to current year
- [ ] Ensure FPL data exists for updated years (dependent on Issue #2)
- [ ] Verify all tests pass with updated fixtures
- [ ] Consider parameterizing Application Year in fixtures for easier maintenance

---

### Issue 10: Add integration tests for California rules

**Labels:** `priority:low`, `testing`, `enhancement`

**Description:**
Once California state configuration is added, comprehensive integration tests are needed to verify correct eligibility determinations.

**Acceptance Criteria:**
- [ ] Create California-specific test fixtures
- [ ] Add integration tests for:
  - Standard Medi-Cal eligibility
  - Expanded eligibility categories
  - Income threshold calculations
  - Immigration status scenarios
  - MCAP (pregnant women) program
  - Working Disabled program
- [ ] Ensure edge cases are covered
- [ ] Document test scenarios and expected outcomes

**Dependencies:**
- Issue #3: Add California state configuration
- Issue #5: Implement California-specific income thresholds
- Issue #6: Add California expanded eligibility categories
- Issue #7: Update immigration status rules

---

### Issue 11: Update Docker base image from ruby:2.3

**Labels:** `priority:low`, `infrastructure`, `security`

**Description:**
The Dockerfile uses `ruby:2.3` base image which is outdated and unsupported.

**Current State:**
```dockerfile
FROM ruby:2.3
```

**Impact:**
- Security vulnerabilities in base image
- Compatibility issues with modern dependencies
- Larger image size compared to modern alternatives

**Acceptance Criteria:**
- [ ] Update base image to modern Ruby version (after Issue #1 is resolved)
- [ ] Consider using slim or alpine variants for smaller image size
- [ ] Update Node.js installation method (consider multi-stage build)
- [ ] Test containerized application with new image
- [ ] Update docker-compose.yml if needed

**Recommended Image:**
```dockerfile
FROM ruby:3.2-slim
```

**Dependencies:**
- Issue #1: Upgrade Ruby from 2.3 to modern version

---

### Issue 12: Address TODO comments in vendor code

**Labels:** `priority:low`, `tech-debt`, `maintenance`

**Description:**
Multiple TODO comments exist in vendor JavaScript libraries that shipped with Angular and jQuery.

**Affected Files:**
- `app/assets/javascripts/jquery.validate.js` - 1 TODO
- `app/assets/components/angular/angular.js` - 18 TODOs
- `app/assets/components/angular-cookies/angular-cookies.js` - 1 TODO
- `test/integration/application_parser_test.rb` - 1 TODO (application code)

**Acceptance Criteria:**
- [ ] Review each TODO and determine if it's relevant to this project
- [ ] For vendor TODOs: Document or remove if not applicable
- [ ] For application TODOs: Create separate issues or resolve
- [ ] Specifically address TODO in `test/integration/application_parser_test.rb`
- [ ] Consider updating vendor libraries to latest versions (will resolve some TODOs)

**Note:** Most vendor TODOs will be resolved when migrating to a modern framework (Issue #8).

---

## Suggested Labels to Create

### Priority Labels
| Label | Color | Description |
|-------|-------|-------------|
| `priority:high` | `#d73a4a` (red) | High priority - requires immediate attention |
| `priority:medium` | `#fbca04` (yellow) | Medium priority - should be addressed soon |
| `priority:low` | `#0e8a16` (green) | Low priority - address when convenient |

### Category Labels
| Label | Color | Description |
|-------|-------|-------------|
| `security` | `#d73a4a` (red) | Security-related issues |
| `infrastructure` | `#1d76db` (blue) | Infrastructure and deployment |
| `data` | `#5319e7` (purple) | Data updates or corrections |
| `enhancement` | `#a2eeef` (cyan) | New feature or enhancement |
| `bug` | `#d73a4a` (red) | Bug fix |
| `tech-debt` | `#fef2c0` (light yellow) | Technical debt |
| `testing` | `#bfd4f2` (light blue) | Testing related |
| `maintenance` | `#c2e0c6` (light green) | Maintenance tasks |
| `frontend` | `#f9d0c4` (light pink) | Frontend related |
| `compliance` | `#e99695` (salmon) | Compliance and regulatory |
| `state-config` | `#bfdadc` (teal) | State configuration |
| `validation` | `#d4c5f9` (lavender) | Validation related |
| `accuracy-critical` | `#b60205` (dark red) | Accuracy critical for business |

---

## Issue Creation Commands

Once GitHub CLI (gh) is available, use the following commands to create these issues:

```bash
# Create labels first
gh label create "priority:high" --color "d73a4a" --description "High priority - requires immediate attention"
gh label create "priority:medium" --color "fbca04" --description "Medium priority - should be addressed soon"
gh label create "priority:low" --color "0e8a16" --description "Low priority - address when convenient"
gh label create "security" --color "d73a4a" --description "Security-related issues"
gh label create "infrastructure" --color "1d76db" --description "Infrastructure and deployment"
gh label create "data" --color "5319e7" --description "Data updates or corrections"
gh label create "enhancement" --color "a2eeef" --description "New feature or enhancement"
gh label create "bug" --color "d73a4a" --description "Bug fix"
gh label create "tech-debt" --color "fef2c0" --description "Technical debt"
gh label create "testing" --color "bfd4f2" --description "Testing related"
gh label create "maintenance" --color "c2e0c6" --description "Maintenance tasks"
gh label create "frontend" --color "f9d0c4" --description "Frontend related"
gh label create "compliance" --color "e99695" --description "Compliance and regulatory"
gh label create "state-config" --color "bfdadc" --description "State configuration"
gh label create "validation" --color "d4c5f9" --description "Validation related"
gh label create "accuracy-critical" --color "b60205" --description "Accuracy critical for business"

# Create High Priority Issues
gh issue create --title "Upgrade Ruby from 2.3 to modern version" --label "priority:high,security,infrastructure" --body-file issue_1_body.md
gh issue create --title "Update FPL data for 2022-2026" --label "priority:high,data,accuracy-critical" --body-file issue_2_body.md
gh issue create --title "Add California state configuration for Medi-Cal rules" --label "priority:high,enhancement,state-config" --body-file issue_3_body.md
gh issue create --title "Update Application Year validation to accept 2022-2026" --label "priority:high,bug,validation" --body-file issue_4_body.md

# Create Medium Priority Issues
gh issue create --title "Implement California-specific income thresholds" --label "priority:medium,enhancement,state-config" --body-file issue_5_body.md
gh issue create --title "Add California expanded eligibility categories" --label "priority:medium,enhancement,state-config" --body-file issue_6_body.md
gh issue create --title "Update immigration status rules for California full-scope Medi-Cal" --label "priority:medium,enhancement,compliance" --body-file issue_7_body.md
gh issue create --title "Migrate from AngularJS 1.x to modern framework" --label "priority:medium,tech-debt,frontend" --body-file issue_8_body.md

# Create Lower Priority Issues
gh issue create --title "Update test fixtures with current dates" --label "priority:low,testing,maintenance" --body-file issue_9_body.md
gh issue create --title "Add integration tests for California rules" --label "priority:low,testing,enhancement" --body-file issue_10_body.md
gh issue create --title "Update Docker base image from ruby:2.3" --label "priority:low,infrastructure,security" --body-file issue_11_body.md
gh issue create --title "Address TODO comments in vendor code" --label "priority:low,tech-debt,maintenance" --body-file issue_12_body.md
```

---

*Generated: February 2026*
*Repository: medicaid_eligibility*
*Owner: jnmckay*
