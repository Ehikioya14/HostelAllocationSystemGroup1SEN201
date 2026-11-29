# Hostel Room Allocation System — Test Plan

**Role:** System Modeller / QA  
**Project:** Hostel Room Allocation System (`HostelAllocationSystemGroup1SEN201`)  

---

## 1. Test Scope & Strategy
This test plan validates functional correctness, business rule enforcement (gender matching, room capacity, duplicate ID prevention), reporting accuracy, and file persistence across the console interface and service layer.

---

## 2. Test Cases (T1–T19)

| Test ID | Feature / Module | Preconditions | Input / Action | Expected Result | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **T1** | Application Startup & Data Load | System initialized; `Data/` directory exists | Launch the console application | Main menu displays cleanly; existing records load without runtime exceptions | Pending |
| **T2** | Add Student — Valid Input | Student ID `S001` does not exist | Enter ID `S001`, Name `Adaeze Okafor`, Gender `Female`, Level `200` | Student `S001` is registered and saved to storage with `AllocatedRoom = None` | Pending |
| **T3** | Add Student — Duplicate ID | Student `S001` already exists | Attempt to add another student with ID `S001` | System rejects the duplicate ID and displays a clear validation error | Pending |
| **T4** | Add Student — Invalid Fields | System running | Submit empty student name or invalid gender value (e.g., `Unknown`) | System rejects the entry and prompts for valid student details | Pending |
| **T5** | Add Hostel Room — Valid Input | Room `R101` does not exist | Enter Room ID `R101`, Hostel `Block A`, Gender `Female`, Capacity `4` | Room `R101` is created with `0/4` occupants and `Available` status | Pending |
| **T6** | Add Hostel Room — Duplicate Room ID | Room `R101` already exists | Attempt to add another room with ID `R101` | System rejects the duplicate Room ID with an appropriate error message | Pending |
| **T7** | Add Hostel Room — Invalid Capacity | System running | Enter capacity `0` or `-2` when creating a room | System rejects non-positive capacity values and requires capacity >= 1 | Pending |
| **T8** | Allocate Room — Happy Path | Unallocated Female student `S001`; Female room `R101` (`0/4`) | Select Allocate Room and assign `S001` to `R101` | `S001` is assigned to `R101`; room occupancy updates to `1/4` | Pending |
| **T9** | Allocate Room — Gender Mismatch | Male student `S002`; Female room `R101` (`1/4`) | Attempt to allocate Male student `S002` to Female room `R101` | Allocation is blocked due to gender mismatch; occupancy remains `1/4` | Pending |
| **T10** | Allocate Room — Room Full | Room `R102` is at full capacity (`2/2`); unallocated student `S003` | Attempt to allocate `S003` to full room `R102` | Allocation is blocked with a "Room at full capacity" message | Pending |
| **T11** | Allocate Room — Already Allocated Student | Student `S001` is already assigned to `R101` | Attempt to allocate `S001` again without deallocating first | System prevents double allocation and notifies that `S001` already has a room | Pending |
| **T12** | Allocate Room — Non-Existent ID | Student `S999` or Room `R999` does not exist | Attempt allocation using `S999` or `R999` | System displays a "Student/Room not found" error without crashing | Pending |
| **T13** | Deallocate / Vacate Room | Student `S001` is allocated to `R101` (`1/4`) | Select Deallocate Room for student `S001` | `S001` is removed from `R101`; student status resets and occupancy drops to `0/4` | Pending |
| **T14** | Deallocate — Unallocated Student | Student `S004` has no assigned room | Attempt to deallocate `S004` | System reports that the student is not currently assigned to any room | Pending |
| **T15** | View Student & Room Details | Students and rooms exist in the system | Query student `S001` and room `R101` from the menu | Accurate profile, assigned room, and current occupant list are displayed | Pending |
| **T16** | View Available Rooms Filter | Mix of full (`2/2`) and partially open (`1/4`) rooms | Select View Available Rooms | Only rooms with `CurrentOccupancy < Capacity` are listed | Pending |
| **T17** | Occupancy Summary Report | Multiple hostels/rooms with varying occupancy | Generate Hostel Occupancy Report | Total capacity, occupied beds, vacant beds, and occupancy % match actual records | Pending |
| **T18** | Data Persistence Across Restart | `S001` allocated to `R101` in current session | Exit the application cleanly and restart it | `S001` and `R101` (`1/4`) reload intact from the data file | Pending |
| **T19** | Menu Navigation & Invalid Input | Main console menu displayed | Enter non-numeric text (e.g., `abc`) or out-of-range menu option (`99`) | System handles invalid input gracefully and re-displays the menu without crashing | Pending |

---

## 3. Exit Criteria
* All 19 test cases (`T1`–`T19`) executed against the compiled `HostelAllocationSystem` build.
* Zero critical or high-severity defects (no crashes, data corruption, or rule bypasses on gender/capacity).