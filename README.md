# ClinicBook — Outpatient Appointment & Clinic Management Portal

A full-stack, role-based healthcare scheduling web application built with **ASP.NET Core MVC (.NET 9)**, **Entity Framework Core**, and **Microsoft SQL Server**. Designed to streamline outpatient specialist discovery, real-time slot booking, and front-desk clinic operations.

- **Live Demo:** https://clinicbookwithmp.runasp.net
- **GitHub Repository:** https://github.com/MrMaheshPawar/ClinicBook.Web
- **Developer:** [Mahesh Sudam Pawar](https://www.linkedin.com/in/mahesh-pawar-a61934203)

---

## Key Features & Engineering Highlights

- **Cookie Authentication & Role-Based Access Control (RBAC):** Secure patient registration and sign-in using salted `PasswordHasher<User>`, encrypted HTTP-only cookies, and strict `[Authorize(Roles = "...")]` separation between **Patient** and **Admin** portals.
- **Specialist Directory & Live Filtering:** Search doctors by name or filter across medical departments with real-time availability badges and consultation fees.
- **Real-Time Slot Booking & Double-Booking Lock:** Interactive date picker powered by asynchronous `fetch()` (`GetBookedSlots`) backed by a SQL Server **filtered unique index** (`[Status] <> 'Cancelled'`) to prevent race-condition double bookings.
- **IDOR-Protected Patient Portal (`My Appointments`):** Patients can track appointment statuses (`Pending`, `Approved`, `Completed`, `Cancelled`) and cancel upcoming bookings with ownership validation (`PatientId == currentUserId`) to immediately release the slot.
- **Admin Operations Dashboard:** Live KPI cards, status filter tabs, `Approve → Mark Completed / Cancel` workflow, specialist onboarding modal, and doctor availability toggles.
- **Gemini AI Home-Care & Triage Assistant:** Integrated Google Gemini API (`gemini-3.5-flash-lite`) via server-side `IHttpClientFactory` with strict clinical safety guardrails to provide multilingual (Marathi, Hindi, English) home remedies, first-aid steps, and red-flag awareness without exposing API keys on the client.

---

## Tech Stack

- **Backend:** C#, .NET 9, ASP.NET Core MVC (Controllers, ViewModels, Razor Views)
- **Database & ORM:** Microsoft SQL Server, Entity Framework Core (Code-First Migrations & Auto-Seeding)
- **Security:** Cookie Authentication, Salted Password Hashing, Anti-Forgery Tokens (`[ValidateAntiForgeryToken]`), IDOR Protection
- **Frontend:** HTML5, Custom Medical Teal SaaS CSS, Bootstrap 5, Bootstrap Icons, Vanilla JavaScript (`fetch`)
- **Cloud & Tools:** Microsoft Azure App Service, Azure SQL, Git, GitHub, Visual Studio 2022

---

## Recruiter Demo Credentials

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@clinicbook.com` | `Admin@123` |
| **Patient** | `mahesh@clinicbook.com` | `Patient@123` |

---

## Application Screenshots (Output)

### 1. Specialist Directory & Search
<img width="1920" height="2135" alt="ClinicBook Home Page" src="https://github.com/user-attachments/assets/38b06536-1a5f-48bb-8eb4-759f8c5ddb2f" />

### 2. Real-Time Slot Booking
<img width="1920" height="1066" alt="ClinicBook Patient Page" src="https://github.com/user-attachments/assets/651c7799-ae8b-4303-a24d-1ad21f67e866" />

### 3. Admin Operations Dashboard
<img width="1920" height="1988" alt="ClinicBook Admin Page" src="https://github.com/user-attachments/assets/bdb74ed7-1802-4661-b294-90c4e8802814" />


---

## Run Locally

1. Clone the repository:
   ```bash
   git clone [https://github.com/MrMaheshPawar/ClinicBook.Web.git](https://github.com/MrMaheshPawar/ClinicBook.Web.git)
