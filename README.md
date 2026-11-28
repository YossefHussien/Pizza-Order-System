Pizza Order System

A Windows Forms application built with C# that lets a customer build a pizza order and see a live summary with the total price. Developed as a hands-on practice project for working with WinForms controls.

Features

* Pizza Size: Small, Medium, or Large (RadioButtons).
* Crust Type: Thin, Thick, or Stuffed (RadioButtons).
* Toppings: Extra Cheese, Mushrooms, Olives, and Pepperoni (CheckBoxes), with any combination allowed.
* Where to Eat: Eat In or Take Out options.
* Live Order Summary: The size, crust, toppings, and total price (in EGP) update instantly as the user changes any option.
* Place Order: Asks for confirmation using a MessageBox, then locks the options once the order is placed.
* Clear: Resets the form to its default selections.

Controls & Concepts Applied

* Language: C#
* Framework: .NET (Windows Forms)
* Controls: Form, GroupBox, RadioButton, CheckBox, Label, Button, MessageBox
* Event Handling: CheckedChanged and Click events
* Tag Property: Each option stores its price in the control's Tag, and the total is calculated from them
* Clean Logic: Small methods for each job (price calculation, summary updates, form reset)

How to Run the Project

1. Clone this repository:

git clone https://github.com/YossefHussien/Pizza-Order-System.git

2. Open the .sln file in Visual Studio.
3. Build and run the project.
