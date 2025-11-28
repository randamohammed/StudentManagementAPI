# 📚 Student Management API & Console Client App

![.NET](https://img.shields.io/badge/.NET-6-blue)
![C#](https://img.shields.io/badge/C%23-Modern-green)
![REST API](https://img.shields.io/badge/REST-API-orange)
![Learning Project](https://img.shields.io/badge/Learning-Project-yellow)

A small training project designed to practice and understand **RESTful API** concepts using **.NET**.



---

## 📌 Setup Instructions

**⚠️ Important:** Before running any project, you must create the database:

1. Open SQL Server Management Studio (SSMS) or any SQL client.  
2. Run the script **StudentsDB.sql** included in this repository to create the `StudentsDB` database and tables.  
3. Once the database is ready, run the **Student API** project first.  
4. Optionally, test endpoints using **Swagger**.  
5. Run the **Console Client App**.  
6. Keep the server running for the client to communicate successfully.

The solution contains **two main parts**:

---

## 🏷️ 1. Student API (Server)

The backend server is responsible for:

- **CRUD operations**: Create, Read, Update, and Delete student records.  
- Returning data following **REST standards**.  
- Handling **HTTP status codes** properly.  
- Using **DTOs (Data Transfer Objects)** to transfer data safely.  
- Testing endpoints with **Swagger**.

> **Note:** You must run the API project first to allow the client app to communicate with it.

---

## 🖥️ 2. Console Client (Consumer)

The console application sends requests to the server via HTTP. It allows you to:

- Fetch student data  
- Add new students  
- Update or delete students

> **Important:** The client app will **only work if the API server is running**. If the server is stopped, the client cannot connect or receive data.

---

## 🛠️ Technologies Used

- C#  
- .NET  
- RESTful API  
- Swagger / Postman (for testing)  
- DTO Pattern  
- Console Application

---

## 📌 Setup Instructions

1. Run the **Student API** project first.  
2. Optionally, test endpoints using **Swagger** or **Postman**.  
3. Run the **Console Client App**.  
4. Keep the server running for the client to communicate successfully.

---

## 🎯 Purpose

This project was created as a learning exercise to understand:

- How **APIs** work  
- How **clients consume APIs**  
- Implementing **DTOs** and maintaining **separation between layers**

> If you have suggestions, improvements, or feedback, feel free to **open an issue** or **contribute** 🤍✨

---

## 📎 Tags

`REST API` `C#` `.NET` `DTO` `Client-Server` `Swagger` `Learning Project` `Console App`
