<?php
// Plantilla de configuración. Copie este archivo como conexion.php y coloque
// sus credenciales reales. El archivo conexion.php no debe subirse al repositorio.
define('DB_HOST', '127.0.0.1');
define('DB_PORT', '3306');
define('DB_NAME', 'becas_joven_lourdes');
define('DB_USER', 'root');
define('DB_PASS', 'TU_CONTRASENA');

function conectarBD(): PDO
{
    $dsn = 'mysql:host=' . DB_HOST . ';port=' . DB_PORT . ';dbname=' . DB_NAME . ';charset=utf8mb4';
    $opciones = [
        PDO::ATTR_ERRMODE            => PDO::ERRMODE_EXCEPTION,
        PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
        PDO::ATTR_EMULATE_PREPARES   => false,
    ];
    return new PDO($dsn, DB_USER, DB_PASS, $opciones);
}
