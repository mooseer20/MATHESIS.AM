# MATHESIS.AM

#  its for mathan-studnets who trying hard to solve any mathan problems, with the fully understanding its core concept just using
# the profiles like wolfram alpha and another ones who doesnt show any  step bystep logic of solution


## Structure
- `engine/` — C++ math engine
- `python/` — Python bridge & tooling
- `docs/` — architecture & notes
- `scripts/` — dev automation  (later)

## Solver API

```mermaid
flowchart TB
    Client["HTTP client"]

    subgraph API["solver-api endpoints"]
        Status["GET /api/Solver/Status"]
        Derivative["POST /api/Derivative"]
        Integral["POST /api/Integral"]
        MultiIntegral["POST /api/MultiIntegral"]
        Multivar["POST /api/Multivar"]
        Series["POST /api/Series"]
    end

    Client --> Status
    Client --> Derivative
    Client --> Integral
    Client --> MultiIntegral
    Client --> Multivar
    Client --> Series
