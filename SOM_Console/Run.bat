rem Parameters
rem - Data File Name
rem - SOM Type - 0 for Basic, 1 for Batch
rem - Available metrics
     rem * Canberra: 1
     rem * Euclidiana: 2
     rem * Minkowski 5
     rem * Pearson: 6
     rem * SeparacionAngular: 7
     rem * Discreta: 8
     rem * Infinito: 9
     rem * LInfinito: 11
     rem * FourierDistance: 13
     rem * DTWDistance in R: 14
     rem * DTW_Cost_Function_ndtw: 15
 rem - Height
 rem - Width
 rem - Iterations
 
dotnet run data.txt pesos_10x10_data.txt 1 2 10 10 1000