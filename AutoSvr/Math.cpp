// Math.cpp : Implementation of CMath

#include "pch.h"
#include "Math.h"


// CMath


STDMETHODIMP CMath::Add(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 + op2;
	return S_OK;
}

STDMETHODIMP CMath::Subtract(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 - op2;
	return S_OK;
}

STDMETHODIMP CMath::Multiply(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 * op2;
	return S_OK;
}

STDMETHODIMP CMath::Divide(LONG op1, LONG op2, LONG* pResult)
{
	*pResult = op1 / op2;
	return S_OK;
}
