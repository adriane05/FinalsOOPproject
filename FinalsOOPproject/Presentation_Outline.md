# Final Project Presentation Outline
## Digital Recipe Organizer - C# Console Application with File Handling

---

## Slide 1: Title Slide

• **Project Title:** "Digital Recipe Organizer - A C# Console Application for File Handling"

• **Your Name, Course/Program**

• **Instructor Name**

• **Date**

---

## Slide 2: Introduction

• **Brief Description:**
  - A console-based recipe management system that allows users to store, organize, and manage their personal recipe collection
  - Multi-user application with secure authentication and SHA256 password hashing
  - Spectre.Console-powered UI with animated headers, arrow-key navigation, status badges, and masked login input
  - Persistent data storage using text files with automatic backup/recovery heuristics

• **Problem Statement/Motivation:**
  This project addresses the need for a simple, offline solution to manage personal recipes, tackling the challenge of organizing recipes across different categories such as Main Dishes, Desserts, and Beverages. The application fulfills the requirement for data persistence without the complexity of database systems, while providing a valuable learning opportunity to implement file handling and object-oriented programming principles in C#.

• **Overview of File Handling in C#:**
  File handling is essential for data persistence in console applications, enabling CRUD operations without external databases. This project demonstrates the capabilities of the System.IO namespace—covering directory creation, filename sanitization, redundant writes, recovery heuristics, and the current limitation of storing only shared recipe fields—serving as a foundation for understanding reliable text-based persistence in C# applications.

---
  
## Slide 3: Project Objectives

• **Main Goals:**
  - **Efficient Data Management:** Implement file-based storage for user accounts and recipes
  - **User Authentication:** Create secure login/registration system with SHA256 hashing (login prompts are masked; registration prompts targeted for masking in future update)
  - **CRUD Operations:** Enable Create, Read, Update, and Delete operations for recipes
  - **Data Persistence:** Ensure recipes and user data survive application restarts
  - **Resilient Storage:** Maintain automatic `.bak` copies for users/recipes and auto-heal when primary files are missing or empty
  - **OOP Implementation:** Demonstrate inheritance, polymorphism, and abstraction
  - **User Experience:** Provide intuitive Spectre.Console interface with arrow-key navigation, animated headers, and contextual prompts
  - **Data Organization:** Support multiple recipe categories with specialized attributes

---

## Slide 4: Technologies and Tools Used

• **C# and .NET Framework:**
  - .NET 8.0 (Latest LTS version)
  - C# 12 with modern language features

• **Development Environment:**
  - Visual Studio / Visual Studio Code
  - .NET CLI for package management

• **File Handling Libraries:**
  - `System.IO` namespace
    - `File` class for file operations
    - `StreamWriter` for writing data
    - `File.ReadAllLines()` for reading data
    - `Path` class for path manipulation
    - `Directory` class for directory management

• **Additional Libraries:**
  - **Spectre.Console** (v0.54.0) - Animated figlet headers, arrow-key menu rendering, color-coded status badges, and heavy-bordered tables
  - **System.Security.Cryptography** - SHA256 for password hashing

• **OOP Concepts:**
  - Abstract classes (`Recipe`)
  - Inheritance (`MainDish`, `Dessert`, `Beverage` extend `Recipe`)
  - Interfaces (`IRecipeManager`, `IRecipeActions`)
  - Polymorphism (virtual/override methods)

---

## Slide 5: Features and Functionalities

• **User Management:**
  - User registration with validation
  - Secure login with password hashing (SHA256)
  - Per-user recipe storage (isolated data files)

• **Recipe Management:**
  - **Create:** Add new recipes with category-specific attributes (cooking time, sweetness, drink details captured in-session)
  - **Read:** View all recipes in tabular format with solid borders
  - **Update:** Edit existing recipe details
  - **Bulk Remove:** Select and delete multiple recipes in one action with validation for invalid inputs
  - **Single Delete:** Remove specific recipes directly from the numbered list
  - **Search:** Find recipes by name
  - **Sort:** Organize recipes by name or category

• **Recipe Categories:**
  - **Main Dish:** Includes cooking time and servings
  - **Dessert:** Includes sweetness level and serving temperature
  - **Beverage:** Includes size and drink type
  - **General/Custom:** Flexible category support

• **File Operations:**
  - Automatic file creation for new users
  - Data persistence on application exit (base fields: name, category, ingredients, instructions)
  - Automatic data loading on application start from main or backup files
  - Safe filename sanitization for user-specific files

• **User Interface:**
  - Arrow-key navigation menu system
  - Color-coded console output (success, error, warning, info)
  - Formatted tables with solid borders using Spectre.Console
  - Password masking during input

---

## Slide 6: Application Structure

• **Architecture Overview:**
  - **Layered Architecture:**
    - Presentation Layer: `Program.cs`, `ConsoleUI.cs`
    - Business Logic Layer: `RecipeManager.cs`, `UserManager.cs`
    - Data Layer: File I/O operations
    - Domain Layer: `Recipe.cs` and derived classes

• **Class Structure:**
  ```
  Recipe (Abstract)
  ├── MainDish
  ├── Dessert
  ├── Beverage
  └── ConcreteRecipe

  RecipeManager (implements IRecipeManager)
  UserManager
  UserAccount
  ConsoleUI (Static utility class)
  Program (Entry point)
  ```

• **File Structure:**
  - `users.txt` - Stores all user accounts (`username|passwordHash`)
  - `users_backup.txt` - Automatic backup of user accounts (self-heals if `users.txt` is lost/empty)
  - `data/recipes_{username}.txt` - Per-user recipe storage (currently saves shared recipe fields)
  - `data/recipes_{username}.txt.bak` - Shadow copy for each recipe file
  - Format: Pipe-delimited values (`|`) without type discriminator (limitation highlighted in later slides)

• **Why This Structure:**
  - Separation of concerns (UI, business logic, data access)
  - Extensibility through inheritance and interfaces
  - Single Responsibility Principle
  - Easy to test and maintain

---

## Slide 7: Implementation of File Handling

• **File Creation:**
  ```csharp
  // Automatic directory creation
  Directory.CreateDirectory(directory);
  
  // User-specific file paths
  Path.Combine("data", $"recipes_{sanitizedUser}.txt")
  ```

• **Writing Data:**
  ```csharp
  // Save recipes to file
  using (StreamWriter writer = new StreamWriter(filePath))
  {
      foreach (var recipe in recipes)
          writer.WriteLine(recipe.SaveToFileFormat()); // currently stores base fields + any appended subclass fields
  }
  
  // Save users
  File.WriteAllLines(FilePath, lines);
  ```

• **Reading Data:**
  ```csharp
  // Load recipes
  string[] lines = File.ReadAllLines(filePath);
      foreach (var line in lines)
      {
          string[] data = line.Split('|');
          // Parse base fields; current implementation rebuilds ConcreteRecipe only
      }
  
  // Load users
  foreach (string line in File.ReadAllLines(FilePath))
  {
      string[] parts = line.Split('|');
      // Create UserAccount objects
  }
  ```

• **File Existence Checks:**
  ```csharp
  if (!File.Exists(filePath))
      return; // Handle missing files gracefully
  ```

• **Key System.IO Methods Used:**
  - `File.Exists()` - Check file presence
  - `File.ReadAllLines()` - Read entire file
  - `File.WriteAllLines()` - Write multiple lines
  - `StreamWriter` - Sequential writing with disposal
  - `Path.Combine()` - Cross-platform path building
  - `Path.GetInvalidFileNameChars()` - Filename sanitization
  - `Directory.CreateDirectory()` - Ensure directory exists

---

## Slide 8: Code Example and Explanation

• **Example 1: Saving Recipes to File**
  ```csharp
  public void SaveAll()
  {
      EnsureStorageDirectory();
      using (StreamWriter writer = new StreamWriter(filePath))
      {
          foreach (var recipe in recipes)
              writer.WriteLine(recipe.SaveToFileFormat());
      }
      Console.WriteLine("Recipes saved successfully!");
  }
  ```
  **Explanation:**
  - `EnsureStorageDirectory()` - Creates data directory if missing
  - `using` statement - Ensures proper resource disposal
  - `SaveToFileFormat()` - Polymorphic method returns formatted string
  - Each recipe saved as one line with pipe delimiters

• **Example 2: Loading Recipes from File**
  ```csharp
  public void LoadAll()
  {
      if (!File.Exists(filePath))
          return; // No file = no recipes (new user)
      
      string[] lines = File.ReadAllLines(filePath);
      recipes.Clear();
      foreach (var line in lines)
      {
          string[] data = line.Split('|');
          if (data.Length >= 4)
              recipes.Add(new ConcreteRecipe(
                  data[0], // Name
                  data[2], // Ingredients
                  data[3], // Instructions
                  data[1]  // Category
              ));
      }
  }
  ```
  **Explanation:**
  - Checks file existence before reading
  - Reads all lines at once (efficient for small files)
  - Parses pipe-delimited format
  - Validates data length before creating objects
  - Reconstructs recipe objects from stored data

• **Example 3: Password Hashing and Storage**
  ```csharp
  private static string HashPassword(string password)
  {
      using SHA256 sha = SHA256.Create();
      byte[] bytes = Encoding.UTF8.GetBytes(password);
      byte[] hashBytes = sha.ComputeHash(bytes);
      return Convert.ToHexString(hashBytes);
  }
  ```
  **Explanation:**
  - Uses SHA256 cryptographic hashing
  - Converts password to bytes, then to hash
  - Returns hexadecimal string representation
  - Never stores plaintext passwords

---

## Slide 9: Error Handling and Validation

• **Common File Handling Errors:**
  - **File Not Found:** Handled with `File.Exists()` checks and backup fallbacks
  - **Directory Not Found:** Auto-created with `Directory.CreateDirectory()`
  - **Invalid File Names:** Sanitized using `Path.GetInvalidFileNameChars()`
  - **Access Denied:** Would require try-catch (can be added as enhancement)

• **Validation Techniques:**
  - **Username Validation:**
    - Checks for empty/null values
    - Prevents duplicate usernames (case-insensitive)
    - Trims whitespace
  
  - **Password Validation:**
    - Requires non-empty password
    - Confirmation matching during registration
    - Secure hashing before storage
  
  - **Recipe Data Validation:**
    - Checks array length when parsing file data
    - Validates numeric inputs (cooking time, servings, sweetness)
    - Handles missing or corrupted file data gracefully

• **Data Integrity:**
  - Consistent file format (pipe-delimited)
  - Atomic writes (all recipes saved together)
  - Clear separation between user data files
  - No data loss on application crash (saves on exit)

• **User Input Validation:**
  - Required field checking
  - Integer range validation
  - Menu selection validation
  - Empty collection handling

---

## Slide 10: Challenges and Solutions

• **Challenge 1: User-Specific File Storage**
  - **Problem:** Need to isolate each user's recipes
  - **Solution:** Dynamic file path generation based on username
    ```csharp
    Path.Combine("data", $"recipes_{sanitizedUser}.txt")
    ```
  - **Additional:** Filename sanitization to handle special characters

• **Challenge 2: Data Persistence Across Sessions**
  - **Problem:** Recipes lost when application closes
  - **Solution:** 
    - Automatic save on logout/exit
    - Automatic load on application start
    - Load users before authentication

• **Challenge 3: Password Security**
  - **Problem:** Storing plaintext passwords is insecure
  - **Solution:** SHA256 hashing before storage
  - **Result:** Passwords never stored in readable format

• **Challenge 4: Different Recipe Types with Different Attributes**
  - **Problem:** MainDish, Dessert, Beverage have unique fields
  - **Solution Implemented:** 
    - Abstract base class with common properties
    - Inheritance for specialized recipe types
    - Polymorphic `SaveToFileFormat()` method that appends extra columns
  - **Current Limitation:** Loader recreates `ConcreteRecipe` only, so type-specific data is in-memory per session and needs discriminator support for full persistence

• **Challenge 5: Console UI Limitations**
  - **Problem:** Basic console lacks table formatting
  - **Solution:** Integrated Spectre.Console library for:
    - Professional table rendering with heavy borders
    - Color-coded output and animated headers
    - Arrow-key navigation menus

• **Challenge 6: File Format Consistency**
  - **Problem:** Need reliable parsing of saved data
  - **Solution:** 
    - Consistent pipe-delimited format
    - Validation of data length
    - Graceful handling of corrupted/missing data

---

## Slide 11: Testing and Results

• **Testing Approach:**
  - **Manual Testing:** Tested each feature individually
  - **User Scenarios:** Created multiple test users
  - **Data Persistence:** Verified data survives application restarts
  - **Edge Cases:** Tested empty files, missing files, invalid input

• **Test Cases:**
  1. **User Registration/Login:**
     - Registration validates duplicates and empty inputs ✓
     - Login authenticates against hashed passwords ✓
     - Login password entry masked; registration masking slated for enhancement
  
  2. **Recipe Operations:**
     - Add recipe (all categories) ✓
     - View recipes in table format ✓
     - Edit recipe details (base + category-specific fields) ✓
     - Delete single/multiple recipes ✓
     - Search by name ✓
     - Sort by name/category ✓
  
  3. **File Operations:**
     - Automatic file creation ✓
     - Base data persists across sessions ✓
     - Per-user file isolation ✓
     - Backup recovery triggers when main file missing/empty ✓
     - Known gap: category-specific fields not rehydrated after reload ✗

• **Test Results:**
  - All CRUD operations functional
  - Base recipe data persists correctly across sessions
  - User authentication working securely with hashed storage
  - File handling robust for main/backup flows, but enhanced serialization needed for subclass data
  - UI displays correctly with Spectre-rendered tables and menus

• **Sample Output:**
  - Screenshots of:
    - Login/Registration screens
    - Recipe table with solid borders
    - Recipe details display
    - Menu navigation

---

## Slide 12: Benefits and Applications

• **Advantages of File Handling in Console Applications:**
  - **Simplicity:** No database setup required
  - **Portability:** Data files can be easily backed up or transferred
  - **Lightweight:** Minimal dependencies and resource usage
  - **Learning:** Demonstrates fundamental I/O operations
  - **Offline:** Works without network connectivity
  - **Transparency:** Data format is human-readable (text files)

• **Real-World Applications:**
  - **Personal Recipe Collections:** Home cooks managing family recipes
  - **Configuration Management:** Storing application settings
  - **Data Logging:** Recording application events or user actions
  - **Small Business Inventory:** Simple product/item tracking
  - **Student Grade Books:** Teacher grade management systems
  - **Contact Management:** Personal address book applications
  - **Task/To-Do Lists:** Personal productivity tools

• **Educational Value:**
  - Demonstrates OOP principles in practice
  - Shows file I/O best practices
  - Illustrates separation of concerns
  - Teaches data persistence concepts
  - Introduces security (password hashing)

---

## Slide 13: Future Enhancements

• **Potential Improvements:**
  - **GUI Interface:** 
    - Windows Forms or WPF application
    - More intuitive visual interface
    - Image support for recipes
  
  - **Database Integration:**
    - SQLite for better data management
    - SQL Server for multi-user scenarios
    - Better query capabilities
  
  - **Advanced File Formats:**
    - JSON serialization for structured data (would fix type metadata loss)
    - XML support for recipe sharing
    - CSV export/import functionality
  
  - **Enhanced Features:**
    - Recipe rating system
    - Recipe sharing between users
    - Ingredient search and filtering
    - Recipe recommendations
    - Meal planning calendar
    - Shopping list generation
    - Nutritional information tracking
  
  - **Security Enhancements:**
    - Password strength requirements
    - Account lockout after failed attempts
    - Password reset functionality
    - Encryption for sensitive data
  
  - **User Experience:**
    - Recipe favorites/bookmarks
    - Recipe tags and categories
    - Advanced search (by ingredients, category, etc.)
    - Recipe printing functionality
    - Export to PDF

---

## Slide 14: Conclusion

• **Project Outcome:**
  - Successfully implemented a fully functional recipe management system
  - Demonstrated proficiency in C# file handling operations
  - Applied OOP principles (inheritance, polymorphism, abstraction)
  - Created secure user authentication system
  - Delivered user-friendly console interface with modern UI library

• **Main Achievements:**
  - ✅ Complete CRUD operations for recipes (base data)
  - ✅ Persistent storage for shared fields using file handling
  - ✅ Multi-user support with isolated data
  - ✅ Secure password hashing implementation
  - ✅ Professional console UI with Spectre.Console
  - ✅ Extensible architecture using interfaces and abstract classes
  - ✅ Robust error handling and validation

• **Key Takeaways:**
  - **File Handling:** Mastered System.IO operations for reading, writing, and managing files
  - **OOP Principles:** Applied inheritance, polymorphism, and abstraction in real-world scenario
  - **Data Persistence:** Learned to maintain application state across sessions using text files and backups (understanding current serialization limits)
  - **Security:** Implemented password hashing for user authentication (login masking in place, registration masking pending)
  - **User Experience:** Created intuitive interface with arrow-key navigation and formatted tables
  - **Code Organization:** Structured codebase following separation of concerns

• **What Was Learned:**
  - File I/O operations and best practices
  - Password security and hashing techniques
  - Object-oriented design patterns
  - Console application development
  - Third-party library integration (Spectre.Console)
  - Data serialization and parsing
  - Error handling and input validation

• **Final Thoughts:**
  This project successfully demonstrates the power of file handling in C# console applications, providing a solid foundation for understanding data persistence, OOP principles, and secure application development. The application is functional, well-structured, and ready for future enhancements.

---

## Additional Notes for Presentation:

• **Demo Flow:**
  1. Show application startup and login (highlight masked password entry)
  2. Demonstrate adding a recipe (Main Dish) and capture cooking time/servings
  3. Show recipe table with solid borders
  4. Demonstrate search functionality
  5. Show editing a recipe, including type-specific fields
  6. Demonstrate sorting and multi-select removal
  7. Show file structure (users.txt, backups, recipe files) and explain current serialization limits
  8. Show data persistence (close and reopen) while noting that only base fields reload today

• **Code Highlights to Show:**
  - File reading/writing methods
  - Password hashing implementation
  - Abstract class and inheritance structure
  - Table rendering with Spectre.Console

• **Visual Aids:**
  - Class diagram
  - File structure diagram
  - Screenshots of application in action
  - Code snippets for key methods

