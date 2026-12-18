# compliance-fixtures (C#)
| File | Plants | Should be flagged |
|---|---|---|
| students.sample.json | 3 fake students: name, email, phone, DOB, student ID, SSN-style `000-12-34xx` | PII at rest |
| PiiLogging.cs | 4 log statements printing email, DOB, name, phone, SSN, student ID | PII in logs |
