#region question 1
//a)What is the difference between a class and a struct?
//A class is a reference type while a struct is a value type
//A class stores a reference to an object while a struct holds its own data
//Classes support inheritance but structs cannot inherit from other classes or structs
//Classes are suitable for complex objects while structs are suitable for small and simple data
// //b) Why are classes more suitable than structs for large applications?
// Classes are more suitable for large applications because they support inheritance allow objects to share data through references and are easier to extend and maintain they are also better for managing complex objects
#endregion
#region question 2
//a) Which class is the parent class? 
Shipment is the parent class
//b) Which class is the child class?
ExpressShipment is the child class
//c) What members are inherited by ExpressShipment?
ExpressShipment inherits the public TrackingCode property from the Shipment class
//d) Why is inheritance better than duplicating the same code in multiple classes?
Inheritance allows us to reuse code reduce duplication and make the program easier to maintain and update
#endregion