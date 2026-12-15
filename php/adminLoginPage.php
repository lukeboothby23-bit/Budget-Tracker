<?php session_start();?>

<!DOCTYPE html>
<html lang="en">
    <head>
        <meta charset="utf-8">
        <title>S&M Hotels Admin Login</title>
        <meta name="description" content="">
        <meta name="viewport" content="width=device-width, initial-scale=1">
        <link rel="stylesheet" href="../css/style.css">
        <script src="../js/AdminLoginNavBar.js" defer></script>
    </head>
    <body onload="loadNavbar()">
    <div class="container">
        <div id="navbar-container"></div>
        <div>
            <form action="" method="POST"> <!-- input form for the login -->
                <h1 style="text-align: center; !important">Admin Login</h1>
                <input type="text" name="email" placeholder="Email" required>
                <input type="password" name="password" placeholder="Password" required>
                <button type="submit" name="loginBtn">Sign In</button>
            </form>
        </div>
    </body>
</html>