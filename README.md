# TaskManager
# 📝 Личный таск-менеджер (Personal Task Manager)

Курсовой проект по дисциплине «Разработка приложений на платформе .NET» — десктопное WPF-приложение для управления личными задачами, категориями и сроками выполнения.

Приложение построено на **C# .NET 10**, **WPF**, паттерне **MVVM** и **Entity Framework Core (SQLite)**. База данных создаётся автоматически при первом запуске и заполняется демонстрационными данными.

---

## ✨ Функционал

### 🔐 Авторизация и регистрация
- Регистрация нового пользователя с проверкой уникальности логина.
- Вход в систему по логину и паролю.
- Пароли хранятся в БД в виде **SHA-256 хэша с случайной солью** (16 байт) — открытый текст не сохраняется.
- Выход из аккаунта с возвратом на окно входа.

### 📋 Управление задачами (CRUD)
- Создание задачи с полями:
  - Название (обязательное)
  - Описание
  - Приоритет (`Low` / `Medium` / `High`)
  - Дедлайн (`DatePicker`)
  - Категория (необязательно)
- Редактирование задачи в отдельном окне с предпросмотром.
- Удаление задачи с подтверждением.
- Отметка задачи как выполненной (чекбокс прямо в таблице).
- Цветовая индикация приоритета в списке.

### 🔎 Фильтрация, поиск и сортировка
- Вкладки-фильтры: **Все задачи / Активные / Выполненные / Просроченные**.
- Поиск по названию (регистронезависимый, `LIKE`).
- Фильтр по категории.
- Сортировка:
  - По дате создания (новые)
  - По дедлайну
  - По приоритету
  - По названию

### 🗂 Категории задач
- Отдельная таблица категорий, привязанная к пользователю.
- Добавление, переименование и удаление категорий.
- При удалении категории задачи не удаляются, а остаются без категории (`ON DELETE SET NULL`).

### 📊 Статистика
На главном окне实时 отображается:
- Всего задач
- Выполнено
- Просрочено (не выполнены и дедлайн в прошлом)

---

## 🛠 Стек технологий

| Технология | Назначение |
|---|---|
| **C# / .NET 10** (`net10.0-windows`) | Платформа и язык |
| **WPF** | Пользовательский интерфейс (XAML) |
| **MVVM** | Архитектурный паттерн (собственные `BaseViewModel`, `RelayCommand`) |
| **Entity Framework Core 10** | ORM, Code First |
| **SQLite** | Локальная база данных (`taskmanager.db`) |
| **Microsoft.Extensions.DependencyInjection** | DI-контейнер |
| **SHA-256 + соль** | Безопасное хранение паролей |

Сторонние UI-библиотеки (MahApps, MaterialDesign и т.п.) **не используются** — только стандартные стили WPF.

---

## 🏗 Архитектура проекта

```text
TaskManager/
├── TaskManager.sln
└── TaskManager/
    ├── TaskManager.csproj
    ├── App.xaml / App.xaml.cs          # DI-контейнер, инициализация БД, запуск
    ├── Models/
    │   ├── User.cs                     # Пользователь
    │   ├── Category.cs                 # Категория задач
    │   └── TaskItem.cs                 # Задача + enum TaskPriority
    ├── Data/
    │   ├── AppDbContext.cs             # Контекст EF Core, связи и индексы
    │   └── DbInitializer.cs            # EnsureCreated + seed демо-данных
    ├── Services/
    │   ├── PasswordHasher.cs           # SHA-256 с солью
    │   ├── IAuthService.cs / AuthService.cs
    │   ├── ITaskService.cs / TaskService.cs
    │   └── ICategoryService.cs / CategoryService.cs
    ├── ViewModels/
    │   ├── BaseViewModel.cs            # INotifyPropertyChanged + SetProperty
    │   ├── RelayCommand.cs             # ICommand для привязок
    │   ├── LoginViewModel.cs
    │   ├── RegisterViewModel.cs
    │   ├── MainViewModel.cs
    │   └── TaskEditViewModel.cs
    ├── Views/
    │   ├── LoginWindow.xaml(.cs)
    │   ├── RegisterWindow.xaml(.cs)
    │   ├── MainWindow.xaml(.cs)
    │   └── TaskEditWindow.xaml(.cs)
    └── Converters/
        ├── PriorityToColorConverter.cs
        └── BoolToVisibilityConverter.cs