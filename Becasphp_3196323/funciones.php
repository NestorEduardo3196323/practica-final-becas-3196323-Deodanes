<?php

function e(?string $valor): string
{
    return htmlspecialchars($valor ?? '', ENT_QUOTES, 'UTF-8');
}

function duiValido(string $dui): bool
{
    if (!preg_match('/^\d{8}-\d$/', $dui)) {
        return false;
    }
    $suma = 0;
    for ($i = 0; $i < 8; $i++) {
        $suma += (int) $dui[$i] * (9 - $i);
    }
    $resto = $suma % 10;
    $digito = $resto === 0 ? 0 : 10 - $resto;
    return $digito === (int) $dui[9];
}

function telefonoValido(string $telefono): bool
{
    return (bool) preg_match('/^[67]\d{3}-\d{4}$/', $telefono);
}

function soloLetras(string $texto): bool
{
    return (bool) preg_match('/^[\p{L} ]+$/u', $texto);
}

function calcularEdad(string $fechaIso): ?int
{
    $fecha = DateTime::createFromFormat('Y-m-d', $fechaIso);
    if (!$fecha || $fecha->format('Y-m-d') !== $fechaIso) {
        return null;
    }
    $hoy = new DateTime('today');
    if ($fecha > $hoy) {
        return null;
    }
    return $hoy->diff($fecha)->y;
}

function aDecimal(string $texto)
{
    return filter_var(str_replace(',', '.', trim($texto)), FILTER_VALIDATE_FLOAT);
}
