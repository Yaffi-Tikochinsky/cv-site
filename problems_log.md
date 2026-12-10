# יומן בעיות

## חיפוש עם שפה C# החזיר תוצאות שגויות
- **מה קרה:** בקריאה `search?name=octokit&language=C%23&user=octokit` חזרו repositories של משתמשים אחרים, עם שפה C במקום C#.
- **למה:** השפה הוכנסה לטקסט החיפוש כ-`language:C#`. Octokit לא מקודד את התו `#`, והוא חתך את שאילתת ה-URL. כל מה שאחריו, כולל הפילטר `user:`, אבד.
- **תיקון:** קידוד ערך השפה עם `Uri.EscapeDataString` בתוך `GitHubService.SearchRepositories`. אומת בהרצה חיה: החיפוש מחזיר 3 repositories של `octokit` בשפה C#.
