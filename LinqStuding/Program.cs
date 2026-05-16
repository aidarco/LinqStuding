





string[] people =
{
    "Tom", "Bob", "Sam", "Tim", "Tomas", "Bill",
    "John", "Mike", "Alex", "David", "Daniel",
    "Chris", "James", "Robert", "Michael", "William",
    "Joseph", "Andrew", "Matthew", "Anthony",
    "Mark", "Steven", "Paul", "Kevin", "Brian",
    "George", "Edward", "Jason", "Ryan", "Jacob",
    "Oliver", "Jack", "Harry", "Charlie", "Thomas",
    "Lucas", "Henry", "Oscar", "Leo", "Max"
};

var selectedPeaple = from p in people where p.Length <= 3 select p;

foreach (string person in selectedPeaple)
    Console.WriteLine(person);


var selectedPeaple2 = from p in people where p.ToUpper().StartsWith("T") select p;
foreach (string person in selectedPeaple2)
    Console.WriteLine(person);
