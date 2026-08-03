# Reflection 16

## Student Information
- Lab ID: 26
- Student Name: Mostafa Salah

## Essay Questions and Answers

### Question 1: What is the purpose of routing in ASP.NET Core MVC?
Answer: Routing is the mechanism that matches incoming URLs to the correct controller action. In this lab, the routes were designed so requests such as `/students`, `/students/year/2`, and `/students/intake/itiC` reach the correct views and actions.

### Question 2: How did route constraints help in this project?
Answer: Route constraints limited the values that could be accepted by the URL. For example, the year route only allowed values from 1 to 3, and the custom intake constraint only accepted the code `itiC`. This made the application more secure and more predictable.

### Question 3: Why did `/students/top/3` fail?
Answer: The route for top students was configured with a range constraint that only accepted values from 1 to 2. Because `3` was outside the allowed range, the request did not match the route and the action was not executed.

### Question 4: What was the role of the custom intake constraint?
Answer: The custom constraint checked the incoming intake code before the action ran. It allowed only `itiC` and rejected all other values, which demonstrated how custom route constraints can be added to ASP.NET Core.

### Question 5: Why is the `About` action important in this lab?
Answer: The `About` action shows the difference between conventional routing and attribute routing. It was mapped through a specific attribute route, and it used a query string parameter to filter students according to the minimum GPA value.

### Question 6: What did you learn from this lab?
Answer: I learned how routing, constraints, and controller actions work together in ASP.NET Core MVC. I also learned how to make URLs more meaningful and how to validate values before executing business logic.