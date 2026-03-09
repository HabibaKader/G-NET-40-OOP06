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
        }
    }
}
