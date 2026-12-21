# Changelog

All notable changes to Pure.RelationalSchema.Conditions are documented here.

Format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).

---

## [0.1.0-preview.1.0.0] - 2026-12-21

### Changed

- **Breaking:** `IndexEqualCondition` now compares the index columns in
  order, and `ForeignKeyEqualCondition` compares the referencing and the
  referenced columns each in order. An index on `(A, B)` no longer equals one
  on `(B, A)`, and a composite foreign key `(A, B) -> (X, Y)` no longer equals
  `(B, A) -> (X, Y)`, `(A, B) -> (Y, X)` or `(B, A) -> (Y, X)`. Because
  `TableEqualCondition` and `SchemaEqualCondition` compare indexes and foreign
  keys with these conditions, tables and schemas that differ only in such an
  order are no longer equal either. The conditions now agree with `IndexHash`
  and `ForeignKeyHash` of Pure.RelationalSchema.HashCodes 4.0.0. The columns
  and indexes of a table and the tables and foreign keys of a schema are
  still compared regardless of order.
- **Breaking:** Updated the `Pure.Linq.Conditions` dependency to
  0.1.0-preview.1.0.0 and `Pure.Primitives.String.Operations` to 2.0.0,
  which bring `Pure.Primitives.Bool.Operations` 1.0.0 and `Pure.Primitives`
  4.1.0, whose types throw `NotSupportedException` from `Equals`. Compare
  `BoolValue` instead, and use `x is null`. The conditions in this package
  are unaffected.
