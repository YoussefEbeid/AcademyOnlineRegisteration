Online Registration System for Arab Academy for Science, Technology & Maritime Transport (AASTMT)

Overview

This is a full-stack web application built with ASP.NET Core for the backend API and Blazor WebAssembly for the frontend client. It simulates an online course registration system for university students at AASTMT. Students can log in using their registration number and PIN, view available courses filtered by department and semester, register for sections (with automatic lab assignment), manage enrollments (add/drop, conflict checks), and print their academic schedule.
The system enforces real-world rules:

Student Eligibility: Only active students can register; blocks for graduated, suspended, or withdrawn statuses.
Enrollment Period: Restricted to specific dates 
Department Restrictions: Students can only register for courses in their own department.
Credit Limits: Max 18 credits
Conflicts: Checks schedule and hall overlaps.
Prerequisites & Capacity: Validates prereqs and section availability
Auto-Lab Enrollment: Automatically adds lab sections to lectures with conflict-free scheduling.

Demo Link: http://academyonlineregisteration.runasp.net/

Tech Stack

Backend: ASP.NET Core Web API (.NET), Entity Framework Core (EF Core) with SQL.
Frontend: Blazor WebAssembly (client-side), Bootstrap for UI.
Database: EF Core with seeded entities.
Tools: HttpClient for API calls, IJSRuntime for JS interop (print, storage).
Dependencies: Microsoft.EntityFrameworkCore, Blazor, Bootstrap.
