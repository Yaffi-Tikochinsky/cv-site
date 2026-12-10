# CV Site – שרת Web API

שרת ב-.NET 9 שמציג תיק עבודות (פורטפוליו) מחשבון GitHub של המפתח, ומאפשר חיפוש ציבורי ב-GitHub.

## מבנה

| פרויקט | תפקיד |
|---|---|
| `CvSite.Service` | Class Library: התחברות ל-GitHub (Octokit), Options, Cache (Decorator) |
| `CvSite.Api` | Web API: Controller והגדרת Dependency Injection (כולל Scrutor) |
| `CvSite.Tests` | בדיקות xUnit ללוגיקת ה-Cache |

## הגדרה

1. ב-`CvSite.Api/appsettings.json` למלא את `GitHub:UserName` בשם המשתמש ב-GitHub.
2. ליצור Personal Access Token ב-GitHub (להצגת repositories ציבוריים אין צורך בהרשאות מיוחדות).
3. לשמור את הטוקן ב-User Secrets, מחוץ לקוד:

```powershell
dotnet user-secrets set "GitHub:Token" "<הטוקן>" --project CvSite.Api
```

## הרצה

```powershell
dotnet run --project CvSite.Api --launch-profile http
```

## נקודות הקצה

| נתיב | תיאור |
|---|---|
| `GET /api/portfolio` | ה-repositories של המשתמש: שפות, commit אחרון, כוכבים, מספר pull-requests, קישור לאתר |
| `GET /api/repositories/search?name=&language=&user=` | חיפוש ציבורי. כל הפרמטרים אופציונליים, אך נדרש לפחות אחד. עובד גם בלי טוקן |

## החלטות תכנון

- **פורטפוליו מציג repositories ציבוריים בלבד**, כי הוא מוצג באתר פומבי.
- **מספר pull-requests** הוא כל ה-PRs שנפתחו ב-repo (פתוחים וסגורים). בחיפוש הציבורי GitHub לא מחזיר נתון זה, והערך הוא 0 ואינו נשלף.
- **Cache (אתגר):** `CachedGitHubService` עוטף את `GitHubService` (Decorator, נרשם עם Scrutor). בכל קריאה ל-`GetPortfolio` נבדק מזהה הפעילות האחרונה של המשתמש ב-GitHub (Events API, קריאה אחת). אם לא השתנה, הנתונים מוחזרים מה-Cache. אם השתנה, הם נשלפים מחדש.
- **מגבלה ידועה:** Events API מדווח רק על פעולות שהמשתמש עצמו ביצע. כוכב שמשתמש אחר נתן ל-repo לא נחשב פעילות, ולכן ספירת הכוכבים תתעדכן רק בפעילות הבאה של המשתמש. GitHub גם מציין שאירועים עשויים להתעכב.

## בדיקות

```powershell
dotnet test
```
