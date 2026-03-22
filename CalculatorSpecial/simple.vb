Imports System
Public Class SimpleMath
	Function Add(a As Integer, b As Integer) As Integer
		Return a+b
	End Function
	Function Subtract(a As Integer, b As Integer) As Integer
		Return a-b
	End Function
	Function Multiply(a As Integer, b As Integer) As Integer
		Return a*b
	End Function
	Function Divide(a As Integer, b As Integer) As Integer
		Return a / b
	End Function

    Function Sqrt(a As Double) As Double
        Return Math.Sqrt(a)
    End Function
    Function Ln(a As Double) As Double
        Return Math.Log(a)
    End Function
	Function Lg(a As Double) As Double
		Return Math.Log10(a)
	End Function
End Class
