using MyFirstApp.Helper;

/*
1. ASP.NET WEB APP ( razor page )

    razor page = server-de html + C# qarisiqidir.    
    
    yeni html tek deil C# birbasa sehifenin icindedir
    her sehife oz logic-i ile birlikde yasiyir.
    Bu frontend deyil, bu ASP.NET server texnologiyasidir

    (Logic — proqramın “nə vaxt, niyə və necə” işləyəcəyini təyin edən qaydalardır.)

2. Chain of Responsibility
    Chain of Responsibility =  behavioral design patterndir.
    
    meksedi:
    bir sorgunu ardicil handler ler zencirinden kecirmek hansisi bacarirsa orda dayansin.
    
    
    
3. Middleware
    Middleware = requestin yolda saxlanilib yoxlanmasi, deyisdirilmesi veya dayandirilmasidir

    Clientden gelen her HTTP request controllere birbasa getmir.
    O, ardicil borudan (pipeline) kecir:
    Request
         → Auth
         → Logging
         → Validation
         → Routing
         → Controller
         → Response
    bu borunun her hissesi middleware dir
    
    NƏ EDİR?
    Middleware:

    request-i oxuya bilər
    dəyişə bilər
    tam dayandıra bilər
    response-u dəyişə bilər

    Yəni:
    “Bu request davam edə bilərmi?”
    “Geri nə göndərməliyəm?”

4. MVC (Model View Controller)
    MVC = web tetbiqin strukturunu mecburi sekilde ayiran arxitekturadir.
    Dizayn pattern deyil tam dusunce modelidir. Duz qurulsa gucludur, sehf qurulsa CEHENNEM!
    
    MVC ne zaman secilmelidir?
    boyuk layiye
    bir nece developer
    Temiz arxtektura lazimdir
    Gelecekde genislenme var

    MVC ne zaman sehf secimdir?
    Sade sayt
    2 sehifelik app
    Tek developer
    Telesik is    

---------------------------------------------------

HttpListener ile Views mentiqi ile yazirsiz. En azi 10 sehife

 
 */



var webhost = new WebHost(27001);

webhost.Run();



