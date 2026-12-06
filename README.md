# MATHESIS.AM

MATHESIS.AM is a math project for students who want to understand how problems are solved. It aims to provide step-by-step explanations, unlike tools that show only the final answer.

## Structure

- `engine/` — C++ math engine
- `python/` — Python bridge and tooling
- `solver-api/` — ASP.NET Core API
- `docs/` — architecture notes and documentation
- `scripts/` — development automation (planned)

## Solver API

The diagram shows the current API routes and the request/response data for derivative and multiple-integral operations.

```mermaid
classDiagram
    class Endpoints {
        <<Route>>
        +GET /api/Solver/Status
        +POST /api/Derivative
        +POST /api/MultiIntegral
        +POST /api/Integral
        +POST /api/Multivar
        +POST /api/Series
    }

    class DerivativeRequest {
        +string Expression
        +string Variable
        +int Order
    }

    class DerivativeResponse {
        +string OriginalExpression
        +string Variable
        +int Order
        +string Result
    }

    class MultiIntegralRequest {
        +string Expression
        +string[] Variables
        +double[] LowerBounds
        +double[] UpperBounds
    }

    class MultiIntegralResponse {
        +string Expression
        +string[] Variables
        +double[] LowerBounds
        +double[] UpperBounds
        +string Result
    }

    Endpoints ..> DerivativeRequest : accepts
    Endpoints ..> DerivativeResponse : returns
    Endpoints ..> MultiIntegralRequest : accepts
    Endpoints ..> MultiIntegralResponse : returns
```
