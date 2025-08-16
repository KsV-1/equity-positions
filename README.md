equity-positions/
├── client/         # Angular frontend
├── server/         # .NET Core backend API
├── README.md       # Documentation
└── .gitignore      # Shared ignore rules
|__ TradesTest.docx # Test doc.

# 📊 Equity Positions Web Application

## 📌 Goal
A full-stack web application to maintain **equity positions** based on incoming transactions.

---

## 🚀 Features
- Accepts **Transactions** (Insert / Update / Cancel).
- Maintains **Positions** dynamically after each transaction.
- UI to view and test positions in real-time.
- Full CRUD backend APIs with DB persistence.

---



---

## ⚖️ Business Rules
1. **Positions update after every transaction**.
2. **INSERT** = always 1st version of a Trade.
3. **UPDATE** = changes may occur in SecurityCode / Quantity / Buy/Sell.
4. **CANCEL** = always last version, ignore any changes inside.
5. Transactions can arrive **out of order**.

## 🛠️ Tech Stack
- **Frontend**: Angular  
- **Backend**: .NET Core Web API  
- **Database**: Any DB

## ⚡ Getting Started

1️⃣ Clone Repo
```bash
git clone <repo-url>
cd equity-positions

2️⃣ Setup Frontend
cd client
npm install
ng serve

3️⃣ Setup Backend
cd server
dotnet restore
dotnet run

Backend runs on http://localhost:5066
Frontend runs on http://localhost:4200