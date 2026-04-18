habitaciones = int(input("Ingrese cantidad de habitaciones: "))
banos = int(input("Ingrese cantidad de baños: "))
patios = int(input("Ingrese cantidad de patios: "))

total = (habitaciones * 30) + (banos * 10) + (patios * 15)

print("Total a pagar: S/.", total)