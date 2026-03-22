// dllmain.h : Declaration of module class.

class CAutoSvrModule : public ATL::CAtlDllModuleT< CAutoSvrModule >
{
public :
	DECLARE_LIBID(LIBID_AutoSvrLib)
	DECLARE_REGISTRY_APPID_RESOURCEID(IDR_AUTOSVR, "{2b578730-243f-4363-95f3-2092eb1a8ca6}")
};

extern class CAutoSvrModule _AtlModule;
