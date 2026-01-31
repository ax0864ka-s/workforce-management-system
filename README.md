# Workforce Management System

The **Workforce Management System** is a distributed software application designed to support businesses in managing employee schedules and employment fulfillment. The system facilitates two distinct user roles: **administrators** and **employees**.

* **Administrators** utilize the platform to register and manage employee details, as well as assign, edit, or remove work shifts.
* **Employees** use the client application to view upcoming shifts, view calculated salaries, and perform real-time clock-in and clock-out operations to create work records.

---

## Technologies & Architecture

* **Client Application:** C# .NET MAUI
* **Database:** Microsoft SQL Server (Deployed on Microsoft Azure)
* **Architecture Pattern:** Model-View-ViewModel (MVVM) using the `CommunityToolkit.Mvvm` library
* **ORM:** Microsoft Entity Framework Core

---

## Acknowledgments & Learning Outcomes

While the project is in my own profile it was developed togheter with 2 peers with shared responsibilite as the final group assignment for the course **INFC20: Advanced Database Systems** at the School of Economics and Management, Lund University. 

The course and this project focused on the practical implementation of advanced relational database concepts, including:

* **Database Normalization:** Designing schemas strictly adhering to the Fourth Normal Form (4NF).
* **Distributed Systems:** Deploying a distributed database across multiple Virtual Machines in Azure.
* **Server-Side Logic:** Implementing business logic exclusively via Stored Procedures and Triggers to ensure security and performance.
* **Transaction Management:** Ensuring ACID compliance for safe concurrent data access.
