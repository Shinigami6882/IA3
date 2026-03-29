# 🧠 FSM Sentinel AI in Unity

This project is an **implementation of an AI behavior system using a Finite State Machine (FSM)** in Unity.

The objective is to create a **sentinel NPC** capable of reacting dynamically to the player depending on different environmental conditions, combining **NavMesh navigation**, **state-based logic**, and **player detection systems**.

It is based on the template provided in:  
https://github.com/jjorgeProjects/IA_FSM_Template_BRP

---

## 🎯 Objective

The goal of this project is to:

- Understand and apply the **State design pattern**
- Build an AI system using a **Finite State Machine**
- Implement different behaviors for an NPC
- Use **NavMesh** for movement and pathfinding
- Apply **angle and distance calculations** for player detection

---

## ⚙️ How it works

The NPC behavior is organized through a **Finite State Machine**, where each state defines a specific action and transitions depend on information provided by the environment.

The system includes the following states:

- **Idle** → The NPC waits for 4 seconds at the beginning
- **Patrol** → The NPC follows the waypoints in the level
- **Chase** → The NPC pursues the player if it detects them
- **Attack** → The NPC attacks when the player is within shooting range
- **Flee** → The NPC escapes if the player approaches from behind at a short distance

This structure makes the AI behavior more modular, readable, and easier to maintain.

---

## 🔄 State transitions

The transitions implemented in the FSM are:

- **Idle → Patrol** after 4 seconds
- **Patrol → Chase** if **`CanSeePlayer()`**
- **Chase → Attack** if **`CanAttackPlayer()`**
- **Attack → Chase** if the player leaves attack range
- **Chase → Patrol** if the player is lost for a few seconds
- **Any → Flee** if **`IsPlayerBehind()`** and distance is less than 2 meters
- **Flee → Patrol** after reaching the safe point and waiting for a short delay

---

## 👁️ Detection system

The behavior of the sentinel depends on three main functions:

- **`CanSeePlayer()`** → Checks whether the player is inside the vision range and field of view angle
- **`CanAttackPlayer()`** → Checks whether the player is close enough to attack
- **`IsPlayerBehind()`** → Detects whether the player is behind the NPC using angle calculations

These checks are based on **distance**, **direction vectors**, and **angle calculations**.

---

## 🧩 Implementation details

### 🌍 GameEnvironment

The environment logic is managed through a **sealed class**, which ensures that the system remains reliable and cannot be altered through inheritance.

This helps preserve:

- **Global logic**
- **Game rules**
- **AI consistency**

---

### ⚡ Lazy initialization

Some parts of the environment are not initialized until they are needed.

For example:

- **Pathfinding**
- **Map-related data**
- **Enemy-related information**

This is useful because states such as **Chase** only require certain calculations when the NPC actually enters that state.

---

### 🧠 FSM structure

The project separates responsibilities between:

- **GameEnvironment** → provides information
- **FSM Agent** → handles behavior
- **States** → define actions and transitions

This creates a clear and scalable architecture for the AI.

---

## ✅ Conclusion

This project demonstrates how to build an **NPC behavior system with FSM in Unity**, combining **navigation**, **player detection**, and **state-based decision making**.

It is a practical exercise to better understand how AI agents can react to the player in a dynamic and organized way.

---
