# Architecture Overview

The system is divided into clearly defined layers with well-defined responsibilities to ensure flexibility, maintainability, and the ability to evolve without creating unintended coupling.

## Common

The *Common* layer contains shared building blocks that can be used across all layers of the system.

This includes:

- Abstractions and interfaces
- Enums and shared constants
- Value Objects (e.g., quantities, dimensions, durations)
- Adapters, resolvers, and helper classes
- Extensions that support domain logic without binding to a specific layer

The *Common* layer contains no business logic, but defines shared concepts and semantics that are used consistently across the system.

## Layer 1 – Master Data

Layer 1 contains the fundamental data types on which the application is built.

**Characteristics:**

- Contains master data such as plants, materials, stores, etc.
- Data can be created by the user or imported from external sources (APIs, files, websites, etc.)
- The models represent pure information about entities
- No business rules or decision logic are placed here

Layer 1 serves as the data source and reference point for the other layers.

## Layer 2 – Design

Layer 2 contains models for describing design proposals for what individual garden beds should contain.

**Characteristics:**

- The user creates design elements based on data from Layer 1
- Alternatives, variants, and estimated quantities can be specified
- The models express intention, not action
- No practical, financial, or time-based planning takes place here
- Data in Layer 2 can be overridden or ignored by decisions in Layer 3

Layer 2 represents *“what could we do?”* — not *“what do we do?”*.

## Layer 3 – Decision and Execution

Layer 3 contains decision-making and execution logic for concrete actions in the garden.

**Characteristics:**

- Decides what should actually be purchased, built, and carried out
- Can be created based on Layer 2, but is not constrained by its data
- Can use data directly from Layer 1, from the user’s own searches, or from external data sources
- Contains management of:
  - Finances
  - Time consumption
  - Status and locking of completed or purchased elements
- Can generate statistics, history, and overview of the garden
- Can include functionality for sharing (e.g., galleries, image series, and reports)

Layer 3 represents *“what we actually do”*, based on choices, priorities, and real-world constraints.

## Key Principles

- Layers may only depend downward (Layer 3 → Layer 2 → Layer 1 → Common)
- No layer may contain knowledge of UI implementation
- Decision logic belongs exclusively in Layer 3
- Layer 2 is responsibility- and schema-locked — changes beyond this point require an explicit architectural decision
