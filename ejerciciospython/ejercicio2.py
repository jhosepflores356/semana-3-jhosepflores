kwh = float(input("Ingrese consumo en kWh: "))

subtotal = 5.00 + (kwh * 0.55)
igv = subtotal * 0.18
total = subtotal + igv

print("Subtotal: S/.", subtotal)
print("IGV: S/.", igv)
print("Total a pagar: S/.", total)