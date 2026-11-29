# VAS - Project Format (VPF)

Version: 1.0
Status: Draft

---

# Purpose

This document defines the native project format used by VAS.

VPF (VAS Project Format) is the canonical representation of architecture persisted on disk.

VPF is the primary persistent source of truth.

The Internal Representation is derived from VPF.

Generated source code is derived from IR.

---

# Philosophy

VPF is the native language of VAS.

External technologies are import/export targets.

React is not the project.

Vue is not the project.

TypeScript is not the project.

The VPF project model is the project.

---

# Relationship Model

Workspace
 ↓
VPF
 ↓
Runtime IR
 ↓
Compiler
 ↓
Generated Source

---

External Source
 ↓
Importer
 ↓
VPF
 ↓
Runtime IR

---

# Core Principles

VPF1

VPF is technology independent.

---

VPF2

VPF is architecture focused.

---

VPF3

VPF stores architecture.

Not implementation.

---

VPF4

VPF must be human readable.

---

VPF5

VPF must survive compiler changes.

---

VPF6

VPF must survive framework changes.

---

VPF7

VPF must support lossless roundtrip.

---

# VPF Responsibilities

VPF stores:

- Project Structure
- Modules
- Artifacts
- Symbols
- Types
- Dependencies
- Nodes
- Slots
- Rules
- Metadata
- Transactions
- Snapshots
- Template References

---

VPF does not store:

- Runtime Caches
- Search Indexes
- Dependency Graphs
- Type Graphs
- Compiler State
- Workspace State

---

# Storage Layers

Layer 1

VPF

Persistent Model

---

Layer 2

IR

Runtime Model

---

Layer 3

Generated Outputs

Implementation Model

---

# VPF Structure

Project

 ├─ Metadata
 ├─ Modules
 ├─ Artifacts
 ├─ Types
 ├─ Symbols
 ├─ Dependencies
 ├─ Templates
 ├─ Rules
 ├─ Transactions
 └─ Snapshots

---

# VPF Guarantees

Stable Identity

Versioning

Governance Support

Migration Support

Serialization Safety

Human Readability

Git Compatibility

---

# Compiler Relationship

VPF
 ↓
IR
 ↓
Compiler
 ↓
Output

Compiler never consumes storage directly.

Compiler consumes IR.

---

# Import Relationship

Source
 ↓
Importer
 ↓
VPF
 ↓
IR

Imported data is normalized into VPF.

---

# Identity Preservation

Every entity inside VPF must preserve:

- EntityId
- Ownership
- References
- Version Information

across:

- Import
- Export
- Migration
- Refactoring

---

# Migration Support

VPF versions evolve.

Projects remain migratable.

---

Examples

VPF 1.0
 ↓
Migration
 ↓
VPF 2.0

---

# Long-Term Vision

VPF becomes the universal architecture exchange format of VAS.

Projects may outlive:

- Compilers
- Frameworks
- Languages
- Runtime Implementations

without losing architectural information.

---

# Core Principle

Architecture belongs to VPF.

Execution belongs to IR.

Implementation belongs to Compilers.

Source code is an output.

VPF is the persistent architectural truth of VAS.