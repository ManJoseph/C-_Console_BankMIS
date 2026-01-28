# 🏦 Banking Management Information System (Bank MIS)

A professional console-based banking application built with C# that demonstrates Object-Oriented Programming principles, clean architecture, and robust banking operations.

## 📋 Features

### 💼 Account Management
- **Savings Accounts**: Standard banking accounts with balance protection
- **Current Accounts**: Business accounts with overdraft facility
- **Unique Account Validation**: Prevents duplicate account numbers
- **Account Details Storage**: Secure in-memory storage using dictionaries

### 💰 Banking Operations
- **Deposits**: Add funds to any account with transaction logging
- **Withdrawals**: Secure withdrawal with balance validation
- **Balance Inquiry**: View current balance and account details
- **Transaction History**: Track last 10 transactions per account

### 🛡️ Security & Validation
- **Overdraft Protection**: Current accounts have configurable overdraft limits
- **Insufficient Funds Check**: Prevents withdrawals exceeding available balance
- **Input Validation**: All user inputs are validated for type and range
- **Error Handling**: Comprehensive exception handling with user-friendly messages

## 🏗️ System Architecture

### Core Classes Structure
```
BankingMIS/
├── Program.cs (Main application entry point)
├── Account.cs (Abstract base class)
├── SavingAccount.cs (Savings account implementation)
├── CurrentAccount.cs (Current account implementation)
├── Transaction.cs (Transaction record keeping)
├── Bank.cs (Bank operations and account management)
└── IAccountOperations.cs (Interface for account operations)
```

### Design Patterns Implemented
- **Factory Pattern**: Bank class acts as account factory
- **Strategy Pattern**: Different withdrawal strategies for account types
- **Observer Pattern**: Transaction logging system
- **Repository Pattern**: Bank class manages account storage

## 🚀 Getting Started

### Prerequisites
- [.NET 6.0+ SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022+ or VS Code with C# extension
- Basic understanding of C# and OOP concepts

### Installation & Running

1. **Clone or Download** the project
```bash
git clone https://github.com/ManJoseph/C-_Console_BankMIS.git
cd BankingMIS
```

2. **Build the Project**
```bash
dotnet build
```

3. **Run the Application**
```bash
dotnet run
```

## 📊 Usage Examples

### Creating an Account
```
=== CREATE SAVING ACCOUNT ===
Account Number: 1001
Owner Name: John Doe
Initial Balance: 5000

Savings account created successfully!
Account: 1001
Owner: John Doe
Initial Balance: 5,000.00
```

### Making a Deposit
```
=== DEPOSIT MONEY ===
Enter Account Number: 1001

Account: 1001
Owner: John Doe
Current Balance: 5,000.00

Enter deposit amount: 1500

Successfully deposited 1,500.00
New Balance: 6,500.00
```

### Viewing Account Summary
```
=== ACCOUNT SUMMARY ===
Enter Account Number: 1001

=== ACCOUNT DETAILS ===
Account Number: 1001
Owner: John Doe
Current Balance: 6,500.00
Account Type: SavingAccount

=== RECENT TRANSACTIONS ===
Date & Time       | Type     | Amount     | Balance After
----------------------------------------------------------
2024-01-27 14:30 | Deposit  |   1,500.00 | Bal: 6,500.00
2024-01-27 14:25 | Deposit  |   5,000.00 | Bal: 5,000.00
```

## 🧪 Key Technical Features

### 1. **Transaction Management**
```csharp
// Automatic transaction logging
_transactions.Add(new Transaction(TransactionType.Deposit, amount, Balance));
```

### 2. **Polymorphic Withdrawal**
```csharp
// Savings Account - No overdraft allowed
if (amount > Balance) throw new InvalidOperationException("Insufficient");

// Current Account - Overdraft allowed
if (amount > (Balance + OverdraftLimit)) throw new InvalidOperationException("Exceeds limit");
```

### 3. **Data Encapsulation**
```csharp
public IReadOnlyList<Transaction> GetTransactions(int count = 5)
    => _transactions.TakeLast(count).ToList();
```

### 4. **Interface-Driven Design**
```csharp
public interface IAccountOperations
{
    void Deposit(decimal amount);
    void Withdraw(decimal amount);
    decimal GetBalance();
    IReadOnlyList<Transaction> GetTransactions(int count = 5);
}
```

## 🔧 Extensibility Points

### Adding New Account Types
1. Create new class inheriting from `Account`
2. Implement abstract `Withdraw` method
3. Add creation method in `Bank` class

### Adding New Features
- **Interest Calculation**: Implement in derived account classes
- **Transfer Between Accounts**: Add to `Bank` class
- **Account Statements**: Extend transaction history
- **Persistent Storage**: Replace Dictionary with database

## 📈 Business Logic Rules

| Account Type | Minimum Balance | Overdraft | Interest | Transaction Limit |
|-------------|----------------|-----------|----------|-------------------|
| Savings | $10 | No | 2% p.a. | No limit |
| Current | $0 | $1,000 | 0% | No limit |

## 🧪 Testing the Application

### Sample Test Scenario
```csharp
// Create a savings account
var bank = new Bank();
var account = bank.CreateSavings("1001", "John", 1000);

// Test deposit
account.Deposit(500); // Balance: 1500

// Test withdrawal
account.Withdraw(200); // Balance: 1300

// Test insufficient funds (should throw exception)
account.Withdraw(2000); // Throws "Insufficient"
```

## 🎯 Learning Objectives

This project demonstrates:
- **OOP Principles**: Inheritance, Polymorphism, Encapsulation, Abstraction
- **C# Features**: Abstract classes, Interfaces, Generics, LINQ
- **Design Patterns**: Factory, Strategy, Repository
- **Error Handling**: Structured exception handling
- **Clean Code**: SOLID principles, separation of concerns

## 🚀 Future Enhancements

1. **Database Integration**: SQL Server/MySQL persistence
2. **Web API**: RESTful API for remote access
3. **Authentication**: User login and security
4. **Reporting**: PDF statement generation
5. **Multi-currency Support**: Forex calculations
6. **Mobile App**: Xamarin/MAUI frontend

## 🤝 Contributing

1. Fork the repository
2. Create feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 👨‍💻 Author

**Bank MIS Development Team**
- **Role**: Banking Software Solutions
- **Specialization**: Financial Systems & OOP Applications
- **Contact**: josephmanizabayo7@gmail.com

## 🙏 Acknowledgments

- Inspired by real-world banking systems
- Based on Clean Architecture principles
- Built for educational and demonstration purposes

---

**⭐ Star this repo if you found it useful!**

**💡 Tip**: Use this project as a foundation for learning advanced C# concepts and banking domain modeling. Perfect for students, developers, and anyone interested in financial software development.

---

*Last Updated: January 2024 | Version: 1.0.0 | Status: Production Ready*
