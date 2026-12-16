using System;

// 1. Single Inheritance 
class Person
{
    public string Name;
    public int Age;

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

class Student : Person
{
    public string GroupName;

    public Student(string name, int age, string groupName) : base(name, age)
    {
        GroupName = groupName;
    }

    public void ShowStudentInfo()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, Group: {GroupName}");
    }
}

// 2. Multilevel Inheritance 
class Vehicle
{
    public string Brand;

    public Vehicle(string brand)
    {
        Brand = brand;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Brand: {Brand}");
    }
}

class Car : Vehicle
{
    public int Doors;

    public Car(string brand, int doors) : base(brand)
    {
        Doors = doors;
    }

    public void ShowCarInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Doors: {Doors}");
    }
}

class ElectricCar : Car
{
    public int BatteryCapacity;

    public ElectricCar(string brand, int doors, int batteryCapacity) : base(brand, doors)
    {
        BatteryCapacity = batteryCapacity;
    }

    public void ShowElectricInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Doors: {Doors}, Battery: {BatteryCapacity}");
    }
}

// 3. Hierarchical Inheritance 
class Animal
{
    public string Name;

    public Animal(string name)
    {
        Name = name;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Animal: {Name}");
    }
}

class Dog : Animal
{
    public string Breed;

    public Dog(string name, string breed) : base(name)
    {
        Breed = breed;
    }

    public void ShowDogInfo()
    {
        Console.WriteLine($"Dog: {Name}, Breed: {Breed}");
    }
}

class Cat : Animal
{
    public string Color;

    public Cat(string name, string color) : base(name)
    {
        Color = color;
    }

    public void ShowCatInfo()
    {
        Console.WriteLine($"Cat: {Name}, Color: {Color}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student student = new Student("Mesud", 20, "CS-101");
        student.ShowInfo();
        student.ShowStudentInfo();

        ElectricCar tesla = new ElectricCar("Tesla", 4, 75);
        tesla.ShowInfo();
        tesla.ShowCarInfo();
        tesla.ShowElectricInfo();

        Dog dog = new Dog("Rex", "Labrador");
        Cat cat = new Cat("Mestan", "White");

        dog.ShowInfo();
        dog.ShowDogInfo();

        cat.ShowInfo();
        cat.ShowCatInfo();
    }
}
