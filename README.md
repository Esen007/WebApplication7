
# ASP.NET Core Identity — 5 апта үй тапсырмасы

Бұл жоба ASP.NET Core MVC және .NET 10 арқылы Identity жүйесін іске асырады. Дерекқор провайдері ретінде SQLite қолданылады.

## Іске қосу

```powershell
dotnet restore
dotnet ef database update
dotnet run
```

Браузерде көрсетілген HTTPS мекенжайын ашыңыз. Қосымша іске қосылған кезде `Admin` және `Student` рөлдері автоматты түрде құрылады.

## Алғашқы Admin пайдаланушысы

Құпиясөз репозиторийге жазылмайды. Admin seed жасау үшін user-secrets пайдаланыңыз:

```powershell
dotnet user-secrets init
dotnet user-secrets set "IdentitySeed:AdminEmail" "admin@example.com"
dotnet user-secrets set "IdentitySeed:AdminPassword" "AdminPass123"
dotnet run
```

Құпиясөз Identity талабына сай болуы керек: кемінде 8 таңба, бір бас әріп және бір сан. Admin seed бапталмаса да, рөлдер жасалады және тіркелген әрбір жаңа пайдаланушы `Student` рөлін алады.

## Негізгі компоненттер

- `ApplicationUser : IdentityUser` — `FirstName` және `LastName` өрістері бар пайдаланушы.
- `AppDbContext : IdentityDbContext<ApplicationUser>` — Identity кестелерін EF Core арқылы SQLite-пен байланыстырады.
- `UserManager<ApplicationUser>` — пайдаланушы, пароль және рөлдерді басқарады.
- `SignInManager<ApplicationUser>` — кіру/шығу cookie үдерістерін орындайды.
- `RoleManager<IdentityRole>` — `Admin` және `Student` рөлдерін seed етеді.
- `[Authorize]` — Student тізімін тек кірген пайдаланушыға ашады.
- `[Authorize(Roles = "Admin")]` — Delete әрекетін тек Admin-ге береді.

## Функционалдық тексеру

1. **Тіркелу:** `/Account/Register` бетінде бос деректерді, дұрыс емес email-ді, қысқа парольді және әртүрлі ConfirmPassword мәндерін тексеріңіз. Жарамды дерекпен тіркелгенде пайдаланушы автоматты түрде Student болады.
2. **Email қайталануы:** сол email-мен қайта тіркеліп, «Бұл email бұрын тіркелген» хабарламасын тексеріңіз.
3. **Student рұқсаты:** Student ретінде `/Users` бетіне кіріңіз. Тізім көрінеді, бірақ Delete батырмасы көрсетілмейді. POST Delete сұрауы тікелей жіберілсе де сервер `[Authorize(Roles = "Admin")]` арқылы тыйым салады.
4. **Admin рұқсаты:** seed арқылы жасалған Admin-пен кіріңіз. Student тізімі және Delete батырмасы көрінеді; жоюдан кейін пайдаланушы тізімнен кетеді.
5. **Анонимді пайдаланушы:** Logout жасағаннан кейін `/Users` мекенжайына өтіңіз. `/Account/Login?ReturnUrl=%2FUsers` бетіне бағытталуы керек.
6. **Logout:** Logout тек POST форма арқылы орындалады және anti-forgery token қолданылады.

## Скриншоттар чек-листі

Тапсыру алдында браузерден мына төрт скриншотты репозиторийдің `docs/screenshots/` қалтасына сақтаңыз:

- `01-register.png` — Register формасы және сәтті тіркелу;
- `02-login.png` — Login формасы және кірген пайдаланушы;
- `03-student-denied.png` — Student үшін Delete батырмасының жоқтығы немесе AccessDenied нәтижесі;
- `04-admin-delete.png` — Admin үшін Delete батырмасы және сәтті жою.

## Миграция

Миграция `Data/Migrations/` ішінде сақталған. Жаңа модель өзгерістерінен кейін:

```powershell
dotnet ef migrations add MigrationName
dotnet ef database update
```

`app.db` жергілікті файл болғандықтан `.gitignore` арқылы репозиторийге қосылмайды.

## Қауіпсіздік шешімдері

- Парольдер ашық сақталмайды, Identity хэштеуін қолданады.
- Admin құпиясөзі user-secrets арқылы беріледі.
- Барлық өзгеріс енгізетін POST әрекеттерінде `[ValidateAntiForgeryToken]` бар.
- Return URL тек жергілікті URL болғанда ғана қолданылады.
- Рөл формадағы hidden field арқылы емес, сервердегі `UserManager.AddToRoleAsync` арқылы тағайындалады.
- UI-де Delete батырмасын жасыру серверлік авторизацияны алмастырмайды.

## Қысқа қорытынды

Кездескен негізгі мәселе — Identity кестелері қосылмайынша `UserManager` пайдаланушымен жұмыс істей алмайды. Шешімі: `IdentityDbContext` құрып, `InitialIdentity` миграциясын жасап, іске қосылғанда `Database.MigrateAsync()` орындау. Осыдан кейін рөлдер мен пайдаланушылар тұрақты түрде SQLite дерекқорында сақталады.

## Бақылау тестінің жауаптары

1. Ә — аутентификация пайдаланушыны растайды, авторизация құқықтарын тексереді.
2. А — `UserManager<TUser>`.
3. Ә — `[Authorize]`.
4. А — `SignInManager<TUser>`.
5. А — `Microsoft.AspNetCore.Identity.EntityFrameworkCore`.
6. Ә — `await userManager.AddToRoleAsync(user, "Student")`.
7. Ә — `[Authorize(Roles = "Admin")]`.
8. А — `[ValidateAntiForgeryToken]`.
9. А — `dotnet ef database update`.
10. Ә — қолжетімділікке тыйым салынады.

## Рефлексия жауаптары

1. Hidden field-ті пайдаланушы өзгерте алады. Сондықтан рөлді клиенттен қабылдау қауіпті: пайдаланушы өзін Admin деп көрсете алады. Бұл жобада рөл серверде тіркелгеннен кейін ғана `UserManager` арқылы беріледі.
2. Жоқ. Батырманы жасыру тек интерфейс деңгейіндегі ыңғайлылық. Шабуылшы HTTP сұрауын өзі жібере алады, сондықтан нақты қорғаныс `[Authorize(Roles = "Admin")]` атрибуты арқылы серверде орындалады.
3. Тіркелу сәтсіз болғанда `UserManager.CreateAsync` қайтарған әрбір `IdentityError` `ModelState.AddModelError` арқылы формаға шығарылады. `ILogger` email-ді және операцияның сәтті/сәтсіз болғанын журналға жазады, ал пароль журналға жазылмайды.
