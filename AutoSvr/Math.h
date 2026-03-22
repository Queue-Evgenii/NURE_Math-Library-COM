// Math.h : Declaration of the CMath

#pragma once
#include "resource.h"       // main symbols



#include "AutoSvr_i.h"



#if defined(_WIN32_WCE) && !defined(_CE_DCOM) && !defined(_CE_ALLOW_SINGLE_THREADED_OBJECTS_IN_MTA)
#error "Single-threaded COM objects are not properly supported on Windows CE platform, such as the Windows Mobile platforms that do not include full DCOM support. Define _CE_ALLOW_SINGLE_THREADED_OBJECTS_IN_MTA to force ATL to support creating single-thread COM object's and allow use of it's single-threaded COM object implementations. The threading model in your rgs file was set to 'Free' as that is the only threading model supported in non DCOM Windows CE platforms."
#endif

using namespace ATL;


// CMath

class ATL_NO_VTABLE CMath :
	public CComObjectRootEx<CComSingleThreadModel>,
	public CComCoClass<CMath, &CLSID_MathCComponent>,
	public IDispatchImpl<IMath, &IID_IMath, &LIBID_AutoSvrLib, /*wMajor =*/ 1, /*wMinor =*/ 0>
{
public:
	CMath()
	{
	}

DECLARE_REGISTRY_RESOURCEID(106)


BEGIN_COM_MAP(CMath)
	COM_INTERFACE_ENTRY(IMath)
	COM_INTERFACE_ENTRY(IDispatch)
END_COM_MAP()



	DECLARE_PROTECT_FINAL_CONSTRUCT()

	HRESULT FinalConstruct()
	{
		return S_OK;
	}

	void FinalRelease()
	{
	}

public:



	STDMETHOD(Add)(LONG op1, LONG op2, LONG* pResult);
	STDMETHOD(Subtract)(LONG op1, LONG op2, LONG* pResult);
	STDMETHOD(Multiply)(LONG op1, LONG op2, LONG* pResult);
	STDMETHOD(Divide)(LONG op1, LONG op2, LONG* pResult);
};

OBJECT_ENTRY_AUTO(__uuidof(MathCComponent), CMath)
