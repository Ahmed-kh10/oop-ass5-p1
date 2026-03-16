/*
    Q1-  What is an interface in C#? Why do we use interfaces instead of depending on concrete classes directly?
         Mention at least three benefits of using interfaces.

    A1-   ال Interface في C# هو عقد (Contract) يحدد مجموعة من الدوال (Methods) التي يجب على
          أي Class يطبق هذا الل Interface ان يقوم بتنفيذها

          -----------------------------------------------------

          نستخدمها بدلاً من الاعتماد على Classes مباشرة
          لأنها توفر مرونة وتنظيم أفضل في التصميم

          -----------------------------------------------------

          1- تقليل الاعتماد (Loose Coupling)
          2- دعم تعدد الوراثة (Multiple Inheritance)
          3- تحسين الاختبار (Testability)
 */


/*
 
interface IEnglishSpeaker
{
   void Greet();
}

interface IArabicSpeaker
{
   void Greet();
}

class Translator : IEnglishSpeaker, IArabicSpeaker
{
   public void Greet()
   {
       Console.WriteLine("Hello / Ahlan");
   }
}

    A-Q)  What is the problem with this design? Both interfaces have a method called Greet() — 
        how does the class handle it currently?

    A-A) المشكله ان كلا ال interface يحتي علي اسم الداله لكن ال claas Translator
         ينفذ داله واحده فقط لذلك عند استدعاء الداله Greet() من كائن Translator لا نعلم اي داله سيتم تنفيذها هل هي الخاصه ب IEnglishSpeaker ام الخاصه ب IArabicSpeaker
         سيتم تنفيذ الكود

         -----------------------------------------------------

    B-Q) b) How would you fix this so IEnglishSpeaker.Greet() says "Hello" and 
            IArabicSpeaker.Greet() says "Ahlan"? What is this technique called?

    B-A) نستخدم Explicit Interface Implementation



    class Translator : IEnglishSpeaker, IArabicSpeaker
    {
        void IEnglishSpeaker.Greet()
        {
            Console.WriteLine("Hello");
        }

        void IArabicSpeaker.Greet()
        {
            Console.WriteLine("Ahlan");
        }
    }

        -----------------------------------------------------

     C-Q) After applying your fix, can you call Greet() directly on a Translator object (e.g. translator.Greet())? 
             Why or why not? How do you call each version?  

    C-A) لا لأننا استخدمنا Explicit Interface Implementation , وعشان استعدي كل داله 
         يجب تحويل ال interface الي نوع ال interface المناسب
*/


/*
    Q3 -  Explain the difference between a shallow copy and a deep copy. When would you use each one?
          What is the risk of using a shallow copy when the object has reference-type fields?

    A3 - shallow copy => Shallow Copy يعني إنشاء نسخة جديدة من الكائن لكن
         القيم البسيطة Value Types يتم نسخها فعلا
         أما Reference Types فيتم نسخ المرجع فقط وليس الكائن نفسه

       - deep copy =>  Deep Copy يعني إنشاء نسخة كاملة مستقلة من الكائن
                      يتم إنشاء نسخة جديدة من كل الكائنات المرجعية داخله
 
 
       - نستخدم Shallow Copy عندما

       1- الكائن يحتوي فقط على Value Types    

       2- أو لا توجد مشكلة في مشاركة نفس الكائنات المرجعية              
 



      - نستخدم Deep Copy عندما

       1- الكائن يحتوي على Objects داخلية

       2- نريد أن تكون النسخة مستقلة تماما            
 


     - الخطر ف استخدام ال shallow copy عندما يحتوي الاوبجيكت علي reference type
        فان النسختين تشتركان في نفس الكائن لذلك 
        إذا عدلنا الكائن الداخلي في نسخة
        سيتم التعديل في النسخة الأخرى أيضا    
 */



/*
 
class Department { public string Name; }

class Employee
{
    public string Title;
    public Department Dept;
    public Employee ShallowCopy() => (Employee)this.MemberwiseClone();
}

var e1 = new Employee { Title = "Dev", Dept = new Department { Name = "IT" } };
var e2 = e1.ShallowCopy();

e2.Title = "QA";
e2.Dept.Name = "Testing";

Console.WriteLine($"{e1.Title} - {e1.Dept.Name}");
Console.WriteLine($"{e2.Title} - {e2.Dept.Name}");
 
 
 - output => Dev - Testing 
 - putput => QA - Testing   
 
 */