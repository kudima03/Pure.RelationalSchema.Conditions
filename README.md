# Pure.RelationalSchema.Conditions

`IBool` condition types over relational schema components for the **Pure** ecosystem.

[![.NET build & test](https://github.com/kudima03/Pure.RelationalSchema.Conditions/actions/workflows/build-and-test.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Conditions/actions/workflows/build-and-test.yml)
[![Build and Deploy](https://github.com/kudima03/Pure.RelationalSchema.Conditions/actions/workflows/publish-nuget.yml/badge.svg?branch=main)](https://github.com/kudima03/Pure.RelationalSchema.Conditions/actions/workflows/publish-nuget.yml)
[![NuGet](https://img.shields.io/nuget/v/Pure.RelationalSchema.Conditions)](https://www.nuget.org/packages/Pure.RelationalSchema.Conditions)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## Overview

`Pure.RelationalSchema.Conditions` provides composable `IBool` condition types that evaluate structural predicates over relational schema objects — schemas, tables, columns, indexes, and foreign keys. Each condition is a lazy, immutable value object that implements `IBool` from `Pure.Primitives.Abstractions`.

## Conditions

Each condition takes any number of values and is `true` when all of them are
structurally equal. It throws `ArgumentException` when given no values.

| Condition | Compares |
|---|---|
| `ColumnTypeEqualCondition` | column type names |
| `ColumnEqualCondition` | column names and column types |
| `IndexEqualCondition` | `IsUnique` and the index columns **in order** |
| `ForeignKeyEqualCondition` | referencing and referenced tables, and the referencing and referenced columns, each **in order** |
| `TableEqualCondition` | table names, columns in any order, indexes in any order |
| `SchemaEqualCondition` | schema names, tables in any order, foreign keys in any order |

An index on `(A, B)` is therefore not equal to one on `(B, A)`, and a foreign
key `(A, B) -> (X, Y)` is not equal to `(A, B) -> (Y, X)`, while a table whose
columns or indexes are listed in another order is still equal. These rules
match `IndexHash`, `ForeignKeyHash`, `TableHash` and `SchemaHash` of
[`Pure.RelationalSchema.HashCodes`](https://github.com/kudima03/Pure.RelationalSchema.HashCodes):
two values are equal exactly when their hashes are.

## Design Principles

- **IBool results** — every condition is an `IBool`, keeping results composable within the Pure type system.
- **Lazy evaluation** — conditions are evaluated only when `.BoolValue` is accessed.
- **AOT-compatible** — no reflection; fully compatible with Native AOT compilation.

## Dependencies

- [`Pure.RelationalSchema.Abstractions`](https://github.com/kudima03/Pure.RelationalSchema.Abstractions) — relational schema domain interfaces
- [`Pure.Primitives.Abstractions`](https://github.com/kudima03/Pure.Primitives.Abstractions) — `IBool` interface
