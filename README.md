# Fuzzy Name Matching Engine (.NET)

A configurable **Fuzzy Name Matching engine** built in **C# (.NET)** for comparing two names and producing a **confidence score (0–100)** using fuzzy logic principles.

This engine is designed for **real-world identity matching**, where spelling variations, aliases, prefixes, suffixes, middle names, and partial matches must be handled gracefully.

---

## ✨ Key Highlights

- Fully **configuration-driven** scoring (no hardcoded weights)
- Multiple **penalties and bonuses** with caps and ratios
- Strong **name normalization pipeline**
- Combines **Levenshtein Distance** and **Jaro–Winkler**
- Detailed **score logs** for audit & debugging
- Designed for **high-volume backend services**

---

Fuzzy Match Engine
├── Name Normalizer
├── Similarity Algorithms
│   ├── Levenshtein
│   └── Jaro–Winkler
├── Penalty Rules
├── Bonus Rules
└── Score Aggregator & Logger
