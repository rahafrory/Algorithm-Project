# PassShield 🔐

### Password Strength Checker

PassShield is a C# Windows Forms application designed to analyze password strength and provide recommendations to help users create stronger passwords.

## 📌 Project Overview

The project evaluates passwords based on five basic security criteria and calculates a score out of 100.

## ✨ Features

- Password length validation (at least 8 characters).
- Uppercase letter detection.
- Lowercase letter detection.
- Number detection.
- Special character detection.
- Password strength classification.
- Personalized recommendations based on missing criteria.

## ⚙️ How It Works

The password is evaluated using five criteria:

| Criterion | Score |
|---|---:|
| At least 8 characters | 20 |
| Contains uppercase letters | 20 |
| Contains lowercase letters | 20 |
| Contains numbers | 20 |
| Contains special characters | 20 |
| **Total** | **100** |

### Strength Levels

- **Weak:** 0–40
- **Medium:** 41–80
- **Strong:** 81–100

## 🛠️ Technologies Used

- C#
- .NET Windows Forms
- Visual Studio
- Regular Expressions (Regex)

## 🚀 How to Run

1. Clone or download this repository.
2. Open the `.sln` solution file in Visual Studio.
3. Build the project.
4. Run the application.

## 👥 Team Members

- [Team Member 1]
- [Team Member 2]
- [Team Member 3]
- [Team Member 4] 

## 📚 Academic Project

This project was developed as part of an Algorithms course to apply programming concepts and basic password-strength evaluation techniques.

---

**Note:** PassShield uses basic password-strength rules for educational purposes. Its score is an indicator based on the implemented criteria, not a guarantee of password security.
