# EfCategoriesBrandsApp

Консольний додаток на C# з Entity Framework Core для роботи з категоріями, продуктами та брендами.

## Функції
- Додавання/редагування/видалення категорій, продуктів та брендів
- Soft delete і hard delete продуктів
- Вивід ProductDetailedProfile (усі дані продукту, крім ключа та часових міток)
- Аналітика:
  - Кількість продуктів по брендах
  - Середня ціна по категоріях
  - Вивід продуктів, відсортованих за брендом

## Інструкція запуску
1. Клонувати репозиторій або створити локальну копію.
2. Встановити NuGet пакети:
   - Microsoft.EntityFrameworkCore
   - Microsoft.EntityFrameworkCore.SqlServer
   - Microsoft.EntityFrameworkCore.Tools
3. Створити і застосувати міграції:

Add-Migration AddBrandEntity
Update-Database

4. Запустити `Program.cs` у Visual Studio.
5. Використовувати меню для додавання категорій, брендів та продуктів, а також для аналітики.

## Приклади використання (текстові результати)

### Кількість продуктів по брендах
- Brand A: 3 продукти
- Brand B: 2 продукти
- Brand C: 0 продуктів

### Середня ціна по категоріях
- Категорія 1: 75.00 грн
- Категорія 2: 150.00 грн
- Категорія 3: немає товарів

### Продукти, відсортовані за брендом
- Продукт A | Бренд: Brand A
- Продукт B | Бренд: Brand A
- Продукт C | Бренд: Brand B

### ProductDetailedProfile
- Продукт A | Опис: Опис продукту A | Ціна: 50.00 грн | Категорія: Категорія 1 | Бренд: Brand A
- Продукт B | Опис: Опис продукту B | Ціна: 100.00 грн | Категорія: Категорія 1 | Бренд: Brand A
- Продукт C | Опис: Опис продукту C | Ціна: 200.00 грн | Категорія: Категорія 2 | Бренд: Brand B

## Скріни виконання

### Кількість продуктів по брендах
![Brand Count](screenshots/brand_count.png)

### Середня ціна по категоріях
![Average Price](screenshots/avg_price.png)

### ProductDetailedProfile
![Product Profile](screenshots/product_profile.png)

### Продукти, відсортовані за брендом
![Products by Brand](screenshots/products_by_brand.png)

### Soft Delete
![Soft Delete](screenshots/soft_delete.png)

### Hard Delete
![Hard Delete](screenshots/hard_delete.png)