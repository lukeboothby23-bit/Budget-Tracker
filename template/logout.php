<?php  
session_start();
session_destroy();
session_abort();
session_reset();
header("location:index.html");
?>