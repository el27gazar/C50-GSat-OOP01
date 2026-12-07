Console.WriteLine("El Gazar..");

#region Question 1

//Q1.
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
//=>  not affect on the original copy.(value type)

//b) What happens when a Customer variable is copied into another variable and one variable modifies the object
//=> affect on the original copy.(reference type)

#endregion

#region Question 2
//Q2.
//public struct Shipment
//{
//    public string Description;
//    public double Weight;
//    public decimal deliveryfees;
//}

//a) Identify at least three problems with this design from an encapsulation perspective.
// 1.All fields are public. anyone can access and modify them directly.
//2. No validation => weight and deliveryfees can be negative.
//3. Hard to change later. 
//--------------------------------------------------------
//b) How can private fields and public properties improve this design?
//=> By using private fields and public properties, we can control access to the data
//=> implement validation .
//=> improve encapsulation
#endregion

#region Question 3
//Q3.
#endregion