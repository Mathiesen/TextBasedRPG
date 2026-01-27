# The Legend of Kunz - Text-Based RPG

A console-based role-playing game built with C# and .NET 9.0, featuring character classes, inventory management, combat systems, and explorable areas. Amazing!

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Game Mechanics](#game-mechanics)
- [Architecture & Design Patterns](#architecture--design-patterns)
- [Technologies](#technologies)
- [Development](#development)

## 🎮 Overview

**The Legend of Kunz** is a text-based RPG where players create a character, choose a class, explore various areas, battle enemies, and collect loot. The game features a modular architecture with separate projects for different game systems.

## ✨ Features

### Character System
- **4 Playable Classes:**
  - **Warrior** - High health and defense, starts with Bronze Sword
  - **Mage** - Magic-focused with mana, starts with Wooden Staff
  - **Rogue** - Agile and stealthy, starts with Small Dagger
  - **Warlock** - Dark magic specialist with mana abilities

### Inventory & Items
- Dynamic inventory system with item quality tiers
- **Quality Levels:** Poor, Common, Uncommon, Rare, Epic, Gold
- Color-coded items using the Pastel library
- **Item Types:**
  - Weapons (swords, staffs, daggers, bows)
  - Consumables (health potions, mana potions)
  - Currency (gold with randomized drop amounts)
- Builder pattern for flexible item creation
- Randomized loot drops with configurable drop chances

### Combat & Enemies
- Turn-based combat system
- Enemy types: Skeleton, Goblin, Bandit
- Loot tables for enemy drops
- Attack and defense mechanics

### World & Exploration
- **11 Unique Areas:**
  - Dark Forest
  - Village
  - Ruins
  - Mystical Cave
  - Tranquil Lake
  - Open Field
  - Bandit Camp
  - Dragon Lair
  - And more...
- Area transitions and navigation
- Random encounters in different zones

### Developer Features
- Cheat commands (e.g., `!give item Gold 100`)
- Debug menu for testing enemies

## 📁 Project Structure

```
TextBasedRPG/
├── The legend of Kunz/      # Main game executable
│   ├── Program.cs            # Entry point
│   ├── Game.cs               # Core game loop and menu system
│   └── Exploration.cs        # Area exploration logic
│
├── Common/                   # Shared interfaces and enums
│   ├── ICharacter.cs
│   ├── IClass.cs
│   ├── IInventory.cs
│   ├── IItem.cs
│   ├── ClassEnum.cs
│   ├── ItemEnum.cs
│   ├── QualityEnum.cs
│   └── UserInteraction.cs
│
├── Characters/               # Character system
│   ├── Character.cs          # Abstract base character
│   ├── Player.cs             # Player implementation
│   ├── CharacterFactory.cs   # Factory for character creation
│   ├── Enemies/              # Enemy implementations
│   │   ├── Enemy.cs
│   │   ├── Skeleton.cs
│   │   ├── Goblin.cs
│   │   └── Bandit.cs
│   ├── Strategies/           # Character creation strategies
│   └── LootTables/           # Enemy loot configurations
│
├── Classes/                  # Character class system
│   ├── Class.cs              # Abstract base class
│   ├── ClassFactory.cs
│   └── Implementation/
│       ├── Warrior.cs
│       ├── Mage.cs
│       ├── Rogue.cs
│       └── Warlock.cs
│
├── Items/                    # Item and inventory system
│   ├── Inventory.cs          # Inventory management
│   ├── ItemDictionary.cs     # Item registry
│   ├── QualityColorMapper.cs # Color coding for item quality
│   ├── Builders/             # Builder pattern for items
│   │   ├── ItemBuilder.cs
│   │   ├── WeaponBuilder.cs
│   │   └── GoldBuilder.cs
│   ├── Implementation/       # Concrete item types
│   └── Weapons/              # Weapon implementations
│
├── Areas/                    # Game world areas
│   ├── Area.cs               # Abstract base area
│   ├── AreaFactory.cs        # Area creation and transitions
│   ├── AreaEnum.cs
│   └── Implementation/       # 11 unique areas
│
└── RPGTests/                 # Unit tests
```

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- A terminal/console that supports ANSI color codes (for colored item display)

### Installation

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd TextBasedRPG
   ```

2. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

3. **Build the solution:**
   ```bash
   dotnet build
   ```

4. **Run the game:**
   ```bash
   dotnet run --project "The legend of Kunz"
   ```

### Quick Start

1. Launch the game
2. Enter your character name
3. Choose a class (Warrior, Mage, Rogue, or Warlock)
4. Navigate the main menu:
   - **1. Explore** - Venture into different areas
   - **2. View Inventory** - Check your items and equipment
   - **3. View Stats** - See your character's attributes
   - **4. Exit Game** - Save and quit

## 🎯 Game Mechanics

### Character Stats

Each class has unique base statistics:
- **Health** - Hit points
- **Attack** - Damage dealt
- **Defense** - Damage reduction
- **Mana** - Magic resource (Mage/Warlock only)

### Combat System

Combat follows this flow:
1. Player attacks enemy (Attack - Enemy Defense = Damage)
2. If enemy survives, enemy counter-attacks
3. If enemy dies, player receives loot
4. Player gains experience and levels up

### Inventory Management

- Items are stored with unique GUIDs
- Gold automatically stacks
- Items have drop chances (1-100%)
- Quality affects item color display
- Starting inventory varies by class

### Loot System

- Enemies have randomized loot tables
- Each item has a drop chance percentage
- Gold drops with random amounts (1-10)
- Rare items like "Sword of Thousand Truths" have 1% drop rate

## 🏗️ Architecture & Design Patterns

### Design Patterns Used

1. **Factory Pattern**
   - `CharacterFactory` - Creates players and enemies
   - `ClassFactory` - Instantiates character classes
   - `AreaFactory` - Manages area creation and transitions

2. **Builder Pattern**
   - `ItemBuilder` - Constructs items with fluent API
   - `WeaponBuilder` - Specialized weapon creation
   - `GoldBuilder` - Currency item creation

3. **Strategy Pattern**
   - `ICharacterCreationStrategy` - Different character creation logic
   - `PlayerCreationStrategy` - Player-specific creation
   - `SkeletonCreationStrategy` - Enemy-specific creation

4. **Abstract Factory Pattern**
   - Item creation system with quality variations

### SOLID Principles

- **Single Responsibility**: Each class has one clear purpose
- **Open/Closed**: Extensible through inheritance (Area, Character, Class)
- **Liskov Substitution**: All implementations properly substitute base types
- **Interface Segregation**: Focused interfaces (ICharacter, IClass, IInventory, IItem)
- **Dependency Inversion**: Depends on abstractions (interfaces) not concretions

### Project Dependencies

```
The legend of Kunz
    ↓
    ├── Characters → Common, Items, Classes
    ├── Items → Common
    ├── Areas → (standalone)
    └── Common → (base layer)
```

## 🛠️ Technologies

- **Framework:** .NET 9.0
- **Language:** C# 13
- **Libraries:**
  - [Pastel](https://github.com/silkfire/Pastel) (v4.1.0) - Terminal color output
- **Testing:** xUnit (configured in RPGTests project)

## 💻 Development

### Building from Source

```bash
# Build in Debug mode
dotnet build --configuration Debug

# Build in Release mode
dotnet build --configuration Release
```

### Running Tests

```bash
dotnet test
```

### Debug Commands

While in-game, use cheat commands:
```
!give item Gold 100          # Give yourself 100 gold
!give item SmallHealthPotion # Give yourself a health potion
```

### Adding New Content

#### Adding a New Class
1. Create class in `Classes/Implementation/`
2. Inherit from `Class` base
3. Implement `FillInventory()` method
4. Add to `ClassEnum`
5. Update `ClassFactory`

#### Adding a New Item
1. Add item to `ItemEnum`
2. Define item in `ItemDictionary.InitializeItems()`
3. Use appropriate builder (ItemBuilder/WeaponBuilder)
4. Set quality, drop chance, and stats

#### Adding a New Enemy
1. Create enemy class in `Characters/Enemies/`
2. Inherit from `Enemy` base
3. Add to `CharacterEnum`
4. Create strategy in `Characters/Strategies/`
5. Define loot table in `Characters/LootTables/`

#### Adding a New Area
1. Create area in `Areas/Implementation/`
2. Inherit from `Area` base
3. Implement `Description()` and `RandomEncounter()`
4. Add to `AreaEnum`
5. Update `AreaFactory`

### Code Style

- Follow C# naming conventions (PascalCase for classes, camelCase for fields)
- Use nullable reference types (`?`)
- Prefer dependency injection
- Keep methods focused and under 20 lines
- Use meaningful variable names

## 🎨 Item Quality Colors

Items are displayed with color coding:
- **Poor** - Gray
- **Common** - White
- **Uncommon** - Lawn Green
- **Rare** - Blue
- **Epic** - Purple
- **Gold** - Gold

## 📝 Future Enhancements

Potential features for future development:
- [ ] Save/Load game system
- [ ] More enemy types and bosses
- [ ] Equipment slots (weapon, armor, accessories)
- [ ] Skill trees and abilities
- [ ] Quest system
- [ ] Multiplayer/Co-op mode
- [ ] ASCII art for areas and combat
- [ ] Sound effects (console beeps)
- [ ] Difficulty levels
- [ ] Achievement system

## 📄 License

This project is available for educational purposes.

## 🤝 Contributing

Contributions are welcome! Please follow these steps:
1. Fork the repository
2. Create a feature branch
3. Commit your changes
4. Push to the branch
5. Open a Pull Request

---

**Enjoy your adventure in The Legend of Kunz!** ⚔️🛡️✨
