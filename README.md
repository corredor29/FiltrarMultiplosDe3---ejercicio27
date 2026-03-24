# Filtrar múltiplos de 3 en una lista (C#)

## Descripción

Este programa solicita 15 números enteros, los guarda en una lista (`List<int>`) y luego crea una segunda lista que contiene únicamente los números que son múltiplos de 3.

## Temas utilizados

* `List<int>`
* Ciclo `for`
* Ciclo `foreach`
* Condicionales (`if`)
* Operador módulo (`%`)

## ¿Cómo funciona?

1. Se crea una lista para almacenar los números ingresados.
2. Se solicitan 15 números al usuario.
3. Se crea una segunda lista para los múltiplos de 3.
4. Se recorre la lista original:

   * Si un número es divisible entre 3 (`% 3 == 0`), se agrega a la nueva lista.
5. Se muestran ambas listas en consola.

## Ejemplo de ejecución

```id="2p8xmv"
Ingrese el número 1: 3
Ingrese el número 2: 5
Ingrese el número 3: 6
Ingrese el número 4: 7
...
Ingrese el número 15: 9

Lista original:
3
5
6
7
...
9

Múltiplos de 3:
3
6
9
```

## Notas

* Se usa el operador `%` para verificar divisibilidad.
* La lista original no se modifica.
* Se crea una nueva lista con los resultados filtrados.

---

## Autor 

Felipe Corredor Silva