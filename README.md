# CS2 Server Desk

כלי Windows להפעלת שרת CS2 פרטי ולניהול שלו בעברית ובאנגלית. הממשק נפתח בדפדפן המקומי ומתאים את עצמו לרוחב החלון. אפשר להגדיל או להקטין עם `Ctrl +` ו־`Ctrl -`, ולהחליף שפה בכותרת.

## הפעלה ב־Windows

1. חלץ את חבילת ה־ZIP מדף הגרסאות והפעל את `CS2 Server Desk Web 1.3.0.exe`. אם סגרת את הלשונית, פתח אותה שוב מסמל הכלי באזור ההודעות של Windows. [הורדת הגרסה](../../releases/latest)
2. ב־**הגדרות שרת** בחר מפה, מצב משחק, מספר מקומות והגדרות בוטים. **הפעלת שרת** מתחילה את הסשן.
3. ב־**סשן נוכחי** העתק את פקודת החיבור. ב־CS2 הפעל את קונסולת המפתחים דרך **Settings → Game → Enable Developer Console**, פתח אותה והדבק את הפקודה.

בהפעלה הראשונה הכלי מחפש את CS2 בספריות Steam. אפשר לבחור או לשנות את תיקיית ההתקנה בהגדרות השרת. אם כבר רץ שרת בגרסה הקודמת, עצור אותו לפני הפעלת השרת החדש על אותו פורט או בחר פורט אחר.

## ניהול סשן

- **מפה ומצב משחק** אפשר להחליף בזמן שהשרת פעיל. **החלת חוקים ובוטים** מחילה את ההגדרות ומחליפה את הבוטים כדי שהכמות ורמת הקושי החדשות ייכנסו לתוקף.
- **בוטים** בחר כמות לכל קבוצה עם המחוון או הזן ערך מדויק לידו. בשדה **נשק לבוטים** בחר **סכינים בלבד**, **אקדחים בלבד** או **כל הנשקים**. אם השרת פועל, לחץ על **החלת חוקים ובוטים**. מצב הנשק שקיבל השרת מופיע ב־**סשן נוכחי**.
- **מקומות בשרת** אפשר לבקש עד 64. מצב **1 מול 60** מגדיר 64 מקומות, 60 בוטים בקבוצה שמולך ואיזון אוטומטי כבוי. אם כבר פועל שרת עם קיבולת אחרת, לחץ **הפעלה מחדש והחלת הגדרות** והתחבר שוב לקבוצה שבחרת. אם הקיבולת כבר מתאימה, אפשר ללחוץ **החלת חוקים ובוטים**. כשהמלאי ברמת הקושי שבחרת נגמר, אפשר להשלים מרמות סמוכות. עמוד הסשן מציג את הכמות המבוקשת, את הכמות שהמשחק קיבל ואת מספר הבוטים החיים כרגע.
- **חיים לשחקן** בחר שחקן חי או בוט בלשונית **שחקנים** והחל ערך בין 1 ל־1000 HP. התוסף מוודא את זהות המשתתף ומחיל את הערך מחדש כשהוא מופיע באותו חיבור. אפשר להזין 100 כדי להחזיר את החיים לרמה הרגילה.
- **מגבלות קבוצות** הגדירו קיבולת נפרדת ל־T ול־CT עם התוסף. 0 משאיר את כללי המשחק. שינוי המגבלה חוסם הצטרפויות חדשות מעבר אליה, ומשתתפים שכבר בקבוצה יכולים להישאר. במשחק הבסיס אפשר להגדיר הפרש גודל מותר ואיזון אוטומטי.
- **רנטגן** אפשר להעתיק את פקודת הצפייה המובנית. עם התוסף אפשר גם להדליק ולכבות קווי מתאר לאימון שמופעלים עבור כל המשתתפים בסשן הפרטי. האפליקציה מנהלת תהליך שרת נפרד, ועותק המשחק הרגיל מופעל כרגיל במשך משחק רשמי.
- **תחמושת** אפשר לבחור מצב רגיל, מלאי אינסופי עם טעינה, או ירי רצוף ללא טעינה. יש גם בקרות לאש ידידותית, כסף, זמן סיבוב, זמן הקפאה, סיום חימום והתחלת משחק מחדש.
- **רימונים** הפעל **רימונים שנרכשו ללא הגבלה**, החל את החוקים וקנה את סוג הרימון שתרצה. התוסף מחדש את המלאי אחרי זריקה עד המוות או החלפת המפה. במצב **ללא טעינה**, CS2 שומר על הרימון במלאי.

## חיבור חברים דרך Radmin VPN

1. צור רשת פרטית ב־Radmin VPN וחבר אליה את המארח ואת החברים. כל המשתתפים צריכים גרסת משחק תואמת.
2. בחר **Radmin VPN** בהגדרות השרת, לחץ **זיהוי** או הדבק את כתובת ה־IPv4 שמופיעה אצל המארח ב־Radmin. הזן סיסמת הצטרפות והפעל את השרת.
3. לשליחת פרטי חיבור, העתק את הפקודה עם הסיסמה מתוך **חיבור מהיר**. הפקודה מתאימה גם למארח. אם Windows Firewall חוסם את החיבור, אפשר תעבורת UDP בפורט המשחק עבור `cs2.exe` של השרת במתאם Radmin.
4. אם ההתחברות נדחית בגלל אירוח אנונימי או הגבלת LAN, צור טוקן שרת עבור App ID 730 בחשבון Steam המארח והזן אותו בשדה הטוקן לפני ההפעלה. לאחר סגירת האפליקציה יש להזין מחדש את סיסמת ההצטרפות והטוקן. [טוקן שרת של Steam](https://steamcommunity.com/dev/managegameservers) · [עזרה של Radmin VPN](https://www.radmin-vpn.com/help/index.html) · [הגבלת LAN של Steam](https://help.steampowered.com/en/faqs/view/58CB-73CB-1709-6182)

## התקנת תוסף השרת

הכלי עובד עם ההתקנה הרגילה עבור הפעלה, מפות, בוטים וחוקי המשחק. פרופיל ההגדרות נשמר בחשבון Windows שלך.

כדי להפעיל גם רימונים חוזרים, HP אישי, מגבלות קבוצה קבועות וקווי מתאר באימון, הכן מופע שרת ייעודי עם `Prepare-AddonServer.ps1`. הסקריפט יוצר תיקייה חדשה באותו כונן, מקשר את נכסי המשחק הגדולים ומעתיק קובצי הרצה והגדרות. הוא מתקין את התוסף בתיקייה החדשה. לאחר כל עדכון גדול של CS2 הכינו מופע חדש מגרסת המשחק העדכנית ובחרו אותו באפליקציה.

הורד את חבילת Windows של Metamod ואת חבילת CounterStrikeSharp for Windows **עם ה־Runtime**, בגרסאות שמתאימות ל־CS2 המקומי. הגרסאות ששימשו כאן הן Metamod build 1493 ו־CounterStrikeSharp 1.0.381. [Metamod build 1493](https://mms.alliedmods.net/mmsdrop/2.0/mmsource-2.0.0-git1493-windows.zip) · [CounterStrikeSharp 1.0.381](https://github.com/roflmuffin/CounterStrikeSharp/releases/tag/v1.0.381) · [התקנת CounterStrikeSharp](https://docs.cssharp.dev/docs/guides/getting-started.html)

הרץ ב־PowerShell מתוך התיקייה שחילצת והזן את הנתיבים כשתתבקש.

```powershell
.\Prepare-AddonServer.ps1 `
  -SteamInstall (Read-Host 'CS2 installation folder') `
  -DedicatedRoot (Read-Host 'New dedicated server folder on the same drive') `
  -MetamodZip (Read-Host 'Metamod ZIP path') `
  -CounterStrikeSharpZip (Read-Host 'CounterStrikeSharp ZIP path')
```

לאחר מכן בחר ב־**הגדרות שרת** את התיקייה שהסקריפט יצר.

## בנייה מהמקור

ב־Windows x64 אפשר לבנות את אפליקציית שולחן העבודה באמצעות `Build.ps1` וה־.NET Framework שמגיע עם Windows.

```powershell
dotnet build .\addon\ServerDesk.csproj -c Release -o .\dist\addon
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Build.ps1
```

לבניית התוסף נדרש .NET 10 SDK. הפעלת השרת משתמשת ב־`cs2.exe -dedicated`. ניהול השרת מתבצע באמצעות RCON מוגן בסיסמה אקראית לכל סשן. [תיעוד שרת ייעודי של Valve](https://developer.valvesoftware.com/wiki/Counter-Strike_2/Dedicated_Servers)

## English quick start

Extract the Windows ZIP, open `CS2 Server Desk Web 1.3.0.exe`, and select **English** in the top bar. The app searches your Steam libraries for CS2. In **Server setup**, you can also choose the folder that contains `game\bin\win64\cs2.exe`. Pick a map and mode, then click **Start server**. Adjust bot counts with the team sliders or exact number fields and choose **Bot weapons** for both teams. The **1 vs 60** preset reserves room for your player and can fill from nearby difficulties. Click **Restart server and apply** if the running server uses a different slot count. In **Session**, copy the connection command into the CS2 developer console. [Download the latest release](../../releases/latest)

For friends, select **Radmin VPN**, detect the host's Radmin address, and set a join password. Everyone must join the same private Radmin network. The host may need to allow inbound UDP on the game port for the Radmin adapter. If Steam restricts the anonymous session to LAN clients, enter an App ID 730 server token. [Radmin help](https://www.radmin-vpn.com/help/index.html) · [Steam server tokens](https://steamcommunity.com/dev/managegameservers)

Purchased grenade refills, individual HP, team caps, and training outlines use the bundled Server Desk add-on. Run the PowerShell example above with Windows builds of Metamod and CounterStrikeSharp with Runtime, then select the separate dedicated directory in Server setup.
