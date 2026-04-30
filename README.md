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

