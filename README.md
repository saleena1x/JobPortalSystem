# JobPortalSystem — Full-Stack Recruitment & Job Portal

A full-stack web application built with **ASP.NET Core MVC**, **Entity Framework Core**, and **SQL Server** that connects Employers and Job Seekers through role-based workflows, CV uploads, application tracking, and real-time status notifications.

## Tech Stack
- **Backend:** C#, ASP.NET Core MVC (.NET), ASP.NET Core Identity
- **Database & ORM:** SQL Server, Entity Framework Core (Code-First Migrations)
- **Frontend:** Razor Views, HTML5, CSS3, Bootstrap 5
- **Version Control:** Git & GitHub

## Key Features
- **Role-Based Authentication & Authorization:** Separate registration, login, and access controls for **Employers** and **Applicants** using ASP.NET Core Identity.
- **Employer Workflow:**
  - Create and manage Company Profiles.
  - Post, view, and manage job vacancies (`Full-Time`, `Part-Time`, `Remote`, `Internship`).
  - Review candidate applications, download/view uploaded CVs, and update candidate status (`Submitted`, `Under Review`, `Shortlisted`, `Interview`, `Rejected`, `Hired`).
- **Applicant Workflow:**
  - Browse active vacancies with multi-criteria search & filtering (Job Title/Company, Location, Job Type).
  - Apply to jobs with secure PDF/DOCX CV upload and cover letter.
  - Track application history and receive status update notifications on the personal dashboard.
- **Role-Based Dashboards:** Dedicated analytics cards and recent activity summaries tailored to Employer and Applicant roles.

## Database Schema Overview
- `AspNetUsers` / `AspNetRoles`: Identity authentication and role management (`Employer`, `Applicant`).
- `CompanyProfiles`: Linked one-to-one with Employer users.
- `Vacancies`: Linked one-to-many with `CompanyProfiles`.
- `JobApplications`: Junction entity linking `Vacancies` and Applicant users (`AspNetUsers`), storing CV file paths and application statuses.

## How to Run Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/saleena1x/JobPortalSystem.git](https://github.com/saleena1x/JobPortalSystem.git)
