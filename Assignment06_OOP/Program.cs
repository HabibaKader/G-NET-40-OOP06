namespace Assignment06_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01:Question01

            // Abstraction means showing only the important functionality of an object and hiding the complex implementation details
            // Encapsulation means protecting an object's internal data and controlling access to it using things like private fields and public methods
            // Example: A coffee machine
            // abstraction lets you press "brew" without knowing the internal process
            // while encapsulation hides the heating system and wiring inside the machine

            #endregion

            #region Part01:Question02

            // 1) Abstract class can have fields and implemented methods while interfaces normally only define method signatures
            // 2) A class can inherit from only one abstract class but it can implement multiple interfaces
            // 3) Abstract classes can have constructors interfaces cannot
            // 4) Abstract classes can include access modifiers for members while interface members are typically public

            // Use an abstract class when classes share common code or state
            // and use an interface when you just want to define a capability that many unrelated classes can implement

            #endregion

            #region Part01:Question03

            // a) No because abstract classes cannot be instantiated
            // They are meant to be used only as base classes for other derived classes

            // b) PowerConsumption() is abstract meaning every derived class must implement its own version
            // Status() is virtual so derived classes can override it but are not required to
            // Label() is a concrete method because the base class already provides the full implementation and all appliances can use it

            // c) Calling Status() on a Toaster will return --> Standby
            // This happens because Toaster did not override the virtual Status() method so it uses the base Appliance implementation

            #endregion

            #region Part01:Question04

            // a) A partial class allows a class definition to be split across multiple files
            // Developers use it to organize large classes separate features (like logging) or allow generated code and manual code to coexist

            // b) A partial method is a method whose declaration and implementation can exist in different parts of a partial class
            // If the implementation is deleted the code still compiles because the compiler removes the method call automatically

            // c) An extension method allows adding new methods to an existing type without modifying its source code
            // Rules: it must be inside a static class the method itself must be static and the first parameter must use the "this" keyword to specify the type being extended

            // d) Log: result = 20
            // $20.00
            // The Add method calculates 20 and logs it using the partial method then ToCurrency() formats the double value as a currency string

            #endregion
        }
    }
}
