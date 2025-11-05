// See https://aka.ms/new-console-template for more information
using Tp3_Programacion.Models;
using Tp3_Programacion.Repository;



//Antes que nada me voy atajar, y voy a decir que solo pedia el registro de productos, clientes y ventas, pero no pedia el abm completo :/



bool salir = false;

while(salir == false)
{
    MostrarMenu();
    int option = int.Parse(Console.ReadLine());

    switch (option)
    {
        case 1:
            Console.Clear();
            Console.WriteLine("Registrar un Producto.");
            // Lógica para registrar un producto

            Console.WriteLine("Ingrese el nombre del producto: ");
            string nombreProducto = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(nombreProducto))
            {
                Console.WriteLine("El nombre del producto no puede estar vacío.");
                break;
            }
            var productoexistente = ProductoRepository.ConsultarProducto(nombreProducto);
            if (productoexistente != null)
            {
                Console.WriteLine("El producto ya existe en la base de datos.");
                break;
            }

            int cantidad;
            Console.WriteLine("Ingrese la cantidad del producto: ");
            string cantidadtexto = Console.ReadLine();

            if (!int.TryParse(cantidadtexto, out cantidad) || cantidad < 0)
            {
                Console.WriteLine("Cantidad inválida. Debe ser un número entero no negativo.");
                break;
            }

            cantidad = int.Parse(cantidadtexto);

            decimal precio;
            Console.WriteLine("Ingrese el precio del producto: ");
            string preciotexto = Console.ReadLine();
            if (!decimal.TryParse(preciotexto, out precio) || precio < 0)
            {
                Console.WriteLine("Precio inválido. Debe ser un número decimal no negativo.");
                break;
            }
            precio = decimal.Parse(preciotexto);

            Producto nuevoProducto = new Producto
            {
                Nombre = nombreProducto,
                cantidad = cantidad,
                Precio = precio
            };

            ProductoRepository.GuardarProducto(nuevoProducto);
            Console.WriteLine("Producto registrado exitosamente.");


            break;
        case 2:
            Console.Clear();
            Console.WriteLine("Registrar un Cliente.");
            // Lógica para registrar un cliente
            int dni;
            Console.WriteLine("Ingrese el Dni: ");
            string dnitexto = Console.ReadLine();
            if (!int.TryParse(dnitexto, out dni) || dni < 0)
            {
                Console.WriteLine("DNI inválido. Debe ser un número entero no negativo.");
                break;
            }

            

            var clienteexistente = ClienteRepository.ConsultarCliente(dnitexto);
            if (clienteexistente != null)
            {
                Console.WriteLine("El cliente ya existe en la base de datos.");
                break;
            }

            Console.WriteLine("Ingrese el Nombre: ");
            string nombreCliente = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombreCliente))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                break;
            }

            Console.WriteLine("Ingrese el Apellido: ");
            string apellidoCliente = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(apellidoCliente))
            {
                Console.WriteLine("El apellido no puede estar vacío.");
                break;
            }

            Cliente nuevoCliente = new Cliente
            {
                DNI = dni,
                Nombre = nombreCliente,
                Apellido = apellidoCliente
            };

            ClienteRepository.GuardarCliente(nuevoCliente);
            Console.WriteLine("Cliente registrado exitosamente.");


            break;
        case 3:
            Console.Clear();
            Console.WriteLine("Realizar una Venta.");

            Console.WriteLine("Ingrese el dni del cliente: ");
            string dniCliente = Console.ReadLine();
            var cliente = ClienteRepository.ConsultarCliente(dniCliente);
            if (cliente == null)
            {
                Console.WriteLine("El cliente no existe. Por favor, registre al cliente primero.");
                break;
            }

            Venta nuevaVenta = new Venta
            {
                ClienteId = cliente.ClienteId,
                Fecha = DateTime.Now,
                Total = 0

            };

            VentaRepository.GuardarVenta(nuevaVenta);
            Console.WriteLine($"Venta realizada con el ID:{nuevaVenta.Id} ");

            //agregar los productos.
            bool terminar = false;
            while(terminar == false)
            {
                Console.WriteLine("Ingrese el nombre del producto a agregar (o 'salir' para finalizar): ");
                string nombreProd = Console.ReadLine();
                if (nombreProd.ToLower() == "salir")
                {
                    terminar = true;
                    continue;
                }
                var producto = ProductoRepository.ConsultarProducto(nombreProd);
                if (producto == null)
                {
                    Console.WriteLine("El producto no existe.");
                    continue;
                }
                
                

                Console.WriteLine("Ingrese la cantidad a vender: ");
                int cantVender;
                string cantVenderTexto = Console.ReadLine();
                if (!int.TryParse(cantVenderTexto, out cantVender) || cantVender <= 0)
                {
                    Console.WriteLine("Cantidad inválida. Debe ser un número entero positivo.");
                    continue;
                }
                if (producto.cantidad < cantVender)
                {
                    Console.WriteLine("No hay suficiente stock del producto.");
                    continue;
                }
                cantVender = int.Parse(cantVenderTexto);

                //verificar si el producto ya fue agregado a la venta
                var ventaDetalladaExistente = VentaDetalladaRepository.ConsultarProductoEnVenta(nuevaVenta.Id, producto.ProductoId);
                if (ventaDetalladaExistente != null)
                {
                    Console.WriteLine("El producto ya fue agregado a la venta. Actualizando la cantidad.");
                    ventaDetalladaExistente.Cantidad += cantVender;
                    VentaDetalladaRepository.ActualizarVentaDetallada(ventaDetalladaExistente);
                    //Actualizar el stock del producto
                    producto.cantidad -= cantVender;
                    ProductoRepository.ActualizarProducto(producto);
                    nuevaVenta.Total += cantVender * producto.Precio;
                    VentaRepository.ActualizarTotal(nuevaVenta);
                    continue;
                }
                else
                {
                    VentaDetalla ventaDetalla = new VentaDetalla
                    {
                        VentaId = nuevaVenta.Id,
                        ProductoId = producto.ProductoId,
                        Cantidad = cantVender,
                        PrecioUnitario = producto.Precio
                    };
                    VentaDetalladaRepository.GuardarVentaDetallada(ventaDetalla);
                    //Actualizar el stock del producto
                    producto.cantidad -= cantVender;
                    ProductoRepository.ActualizarProducto(producto);

                    nuevaVenta.Total += ventaDetalla.Cantidad * ventaDetalla.PrecioUnitario;

                    VentaRepository.ActualizarTotal(nuevaVenta);
                }

                    

                


            }



            break;
        case 4:
            Console.Clear();
            //Se mostrara la ganancia por cliente.
            VentaRepository.MostrarGananciaPorCliente();
            Console.WriteLine();
            VentaRepository.MostrarCantidadVentasPorCliente();
            break;
        case 5:
            salir = true;
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida. Intente de nuevo.");
            break;
    }
}


static void MostrarMenu()
{
    Console.WriteLine("=== MENU CONSOLA ===");
    Console.WriteLine("1. Registrar un Producto.");
    Console.WriteLine("2. Registrar un Cliente.");
    Console.WriteLine("3. Realizar una Venta.");
    Console.WriteLine("4. Reporte de venta.");
    Console.WriteLine("5. Salir.");
    Console.Write("Seleccione una opcion: ");
}

