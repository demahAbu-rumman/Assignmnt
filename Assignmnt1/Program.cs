// Assignment 1
//اكتب برنامج يطلب من المستخدم ادخال بياناته

//اسمه 
// عمره 
// الراتب الشهري 
//عدد ساعات العمل اليومية 

//احسب الراتب السنوي 
//احسب عدد ساعات العمل السنوية 
//احسب عدد ساعات العمل الشهرية 
//متوسط الدخل اليومي 
//العمر بعد اربع سنوات
// اطبع النتائج بشكل منسق

Console.WriteLine("--- Employee Data Program ---");

//User information 
Console.WriteLine("Please Enter Your Name");
String userName = Console.ReadLine();

Console.WriteLine("Please Enter Your year of birth");
int userBirthYear = Convert.ToInt32(Console.ReadLine());

int? userAge = null;
//calculate user age
if (userBirthYear >= 1950 && userBirthYear < DateTime.Now.Year)
{
    userAge = DateTime.Now.Year - userBirthYear;
}
else
{
    Console.WriteLine("Invalid year entered");
}

Console.WriteLine("Please Enter Your salary");
double? userSalary = Convert.ToDouble(Console.ReadLine());
if (userSalary < 0)
{
    Console.WriteLine("Invalid Salary entered");
    userSalary = null;
}
Console.WriteLine("Please Enter Your job hours");
int? jobHours = Convert.ToInt32(Console.ReadLine());
if (jobHours < 0)
{
    Console.WriteLine("Invalid Job Hours entered");
    jobHours = null;
}

Console.WriteLine("Please Enter the number of Your Working Days");
int? workingDays = Convert.ToInt32(Console.ReadLine());
if (workingDays < 0)
{
    Console.WriteLine("Invalid Job Hours entered");
    workingDays = null;
}

Console.WriteLine("--- Employee Summary ---");
Console.WriteLine($"Employee Name : {userName}");
Console.WriteLine($"Employee Age : {userAge}");
Console.WriteLine($"Employee Salary : {userSalary}");
Console.WriteLine($"Employee Job Hours : {jobHours}");

// Calculate salary and working hours information
Console.WriteLine($"Your Annual Salary : {userSalary * 12}");
Console.WriteLine($"Your Annual Working Hours : {jobHours * workingDays * 12}");


Console.WriteLine($"Your Monthly Working Hours : {jobHours * workingDays * 4}");


Console.WriteLine($"Your Average Daily Income : {userSalary / workingDays}");

if (userAge != null)
{
    Console.WriteLine($"Your Age after 4 yesrs : {userAge = userAge + 4}");

}

//Assignment 2
// اكتب برنامج يطلب من المستخدم ادخال 
//سعر المنتج 
// عدد القطع المشتراه 
// نوع الزبون (VIP , Regular)


//اذا كان نوع الزبون VIP يمنح خصم 20%
//اذا كان نوع الزبونRegular , اذا كانت القطع المشتراه اكثر من 5 قطع ينح خصم 10%
// احسب السعر النهائي بعد الخصم
// اطبع النتائج بشكل منسق
Console.WriteLine("--- Customer Discount Calculator ---");

Console.WriteLine("Please Enter product price");
double? productPrice = Convert.ToDouble(Console.ReadLine());
if (productPrice < 0)
{
    Console.WriteLine("Invalid product price entered");
    productPrice = null;
}
Console.WriteLine("Please Enter quantity of products: ");
int? productQuantity = Convert.ToInt32(Console.ReadLine());
if (productQuantity < 0)
{
    Console.WriteLine("Invalid product quantity entered");
    productQuantity = null;
}

double? totalPrice = productPrice * productQuantity;

Console.WriteLine("Please enter customer type (VIP or Regular):");
String customerType = Console.ReadLine();
customerType = customerType.ToLower();

switch (customerType)
{
    case "vip":
        Console.WriteLine($"Total product price : {totalPrice}");
        Console.WriteLine("As a VIP customer, you get a 20% discount!");
        Console.WriteLine($"Product price after discount applied is : {productPrice * 0.8}");
        Console.WriteLine($"Total price after discount applied is: {totalPrice * 0.8}");
        break;
    case "regular":
        if (productQuantity > 5)
        {
            Console.WriteLine($"Total product price : {totalPrice}");
            Console.WriteLine("You got a 10 % discount for purchasing more than 5 pieces!");
            Console.WriteLine($"Product price after discount applied is : {productPrice * 0.9}");
            Console.WriteLine($"Total price after discount applied is : {totalPrice * 0.9}");
        }
        else
        {
            Console.WriteLine($"Total product price: {totalPrice}");
            Console.WriteLine("No discount applied");
        }
        break;
    default:
        Console.WriteLine("Invalid customer type entered");
        break;
}
