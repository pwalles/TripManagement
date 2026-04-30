# TripManagement
A robust management system designed for teachers to oversee and track school trips in real-time.
The platform facilitates registration for students and teachers, provides a centralized dashboard for classroom management, and features a live tracking system for student safety.

# Technologies
* Docker
* C#
* .Net
* PostgreSql
* React

# How to Run
1. Opening Docker Desktop, If you don't have it, you can download and install from the website:
   [Download Docker Desktop](https://www.docker.com/products/docker-desktop/)
2. Clone the repository to Visual code
3. In the main folder, open a file called '.env'
4.  Inside the `.env` file, add the following line and set a password of your choice:
   ```env
   DB_PASSWORD=your_password_here
   ```
5. Open the terminal in Visual Code and run the following command to start the container
    ```bash
    docker-compose up --build -d
    ```
6. Open the web browser in the application: `http://localhost:5173`

# Website Usage
Home Page
Upon entering the site, the home page provides three options: student registration, teacher registration, and teacher login
![Home-page](./screenshots/home.png)

Registration & Login
Users can create a new account or log in to an existing one
![Registration page](./screenshots/register.png)

![Registration page](./screenshots/login.png)

Teacher Dashboard & Live Map
When a teacher accesses their personal dashboard, they can view a table of their assigned students alongside an interactive map displaying the students' real-time locations.![Dashboard page](./screenshots/Dashboard.png)

By clicking on a student's location marker, the teacher can view the exact time of the last location update
![UpdateLast page](./screenshots/updateLast.png)

Teachers also have the option to view a complete directory of all other teachers registered for the trip
![Teachers page](./screenshots/teachers.png)
