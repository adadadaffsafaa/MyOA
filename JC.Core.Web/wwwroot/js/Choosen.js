// JScript 文件
function GetObj(objName){
 if(document.getElementById){
  return eval('document.getElementById("' + objName + '")');
 }else if(document.layers){
  return eval("document.layers['" + objName +"']");
 }else{
  return eval('document.all.' + objName);
 }
}

function showDiv(objName, currentnum, totalnum, objSpan)
{

	for(var i=1; i<=totalnum;i++)
	{
		 var obj = GetObj(objName+i);
		 var objSp = GetObj(objSpan+i);

		 if(objSpan===undefined)
         {
		    if(obj!==null)
		    {
		 	    if(i===currentnum) {
				    obj.style.display = "block";
			    }
			    else {
				    obj.style.display = "none";
		        }
		    }
		 }
		 else 
		 {
		     if(obj!==null && objSp!==null)
             {
		 	    if(i===currentnum) {
				    obj.style.display = "block";
				    objSp.className="on";
//				    obj.className = "content";
			    }
			    else {
				    obj.style.display = "none";
				    objSp.className = "";
		        }
		     }
		 }
	}

}

function showDivim(objName, currentnum, totalnum)
{

	for(var i=1; i<=totalnum;i++)
	{
		 var obj = GetObj(objName+i);

	     if(obj!=null)
	     {
	 	    if(i==currentnum) {
			    obj.className = "item2 item2cur";
		    }
		    else {
			    obj.className = "item2";
	        }
	     }
		 
	}

}

/*
function GetObj2(objName){
 if(document.getElementById){
  return eval('document.getElementById("' + objName + '")');
 }else if(document.layers){
  return eval("document.layers['" + objName +"']");
 }else{
  return eval('document.all.' + objName);
 }
}

function SearchNews()
{
 var tx = GetObj2("SearchKeyWord").value.replace('关键词','');
 var domain =window.location.host;
 var key =encodeURI(tx);
 var url ="http://www.google.cn/search?ie=UTF-8&hl=zh-CN&sitesearch="+domain+"&q="+key;
 window.open(url);
}
*/
/*小模块标签*/
function setTab03Syn ( i )
	{
		selectTab03Syn(i);
	}
	
	function selectTab03Syn ( i )
	{
		switch(i){
			case 1:
			document.getElementById("TabTab03Con1").style.display="block";
			document.getElementById("TabTab03Con2").style.display="block";
			document.getElementById("TabTab03Con3").style.display="block";
			document.getElementById("font1").style.color="#fff";
			document.getElementById("font2").style.color="#666";
			document.getElementById("font3").style.color="#666";
			document.getElementById("TabTab03Con1").style.color="#FF0000";
			document.getElementById("TabTab03Con2").style.color="#666";
			document.getElementById("TabTab03Con3").style.color="#666";
			break;
			case 2:
			document.getElementById("TabTab03Con1").style.display="block";
			document.getElementById("TabTab03Con2").style.display="block";
			document.getElementById("TabTab03Con3").style.display="block";
			document.getElementById("font1").style.color="#666";
			document.getElementById("font2").style.color="#fff";
			document.getElementById("font3").style.color="#666";
			document.getElementById("TabTab03Con1").style.color="#666";
			document.getElementById("TabTab03Con2").style.color="#FF0000";
			document.getElementById("TabTab03Con3").style.color="#666";
			break;
			case 3:
			document.getElementById("TabTab03Con1").style.display="block";
			document.getElementById("TabTab03Con2").style.display="block";
			document.getElementById("TabTab03Con3").style.display="block";
			document.getElementById("font1").style.color="#666";
			document.getElementById("font2").style.color="#666";
			document.getElementById("font3").style.color="#fff";
			document.getElementById("TabTab03Con1").style.color="#666";
			document.getElementById("TabTab03Con2").style.color="#666";
			document.getElementById("TabTab03Con3").style.color="#FF0000";
			break;
		}
	}
	
	/*小模块标签*/
	function setTab03Syn1 ( i )
	{
		selectTab03Syn1(i);
	}
	
	function selectTab03Syn1 ( i )
	{
		switch(i){
			case 1:
			document.getElementById("TabTab03Con11").style.display="block";
			document.getElementById("TabTab03Con12").style.display="block";
			document.getElementById("TabTab03Con13").style.display="block";
			document.getElementById("font11").style.color="#fff";
			document.getElementById("font12").style.color="#666";
			document.getElementById("font13").style.color="#666";
			document.getElementById("TabTab03Con11").style.color="#FF0000";
			document.getElementById("TabTab03Con12").style.color="#666";
			document.getElementById("TabTab03Con13").style.color="#666";
			break;
			case 2:
			document.getElementById("TabTab03Con11").style.display="block";
			document.getElementById("TabTab03Con12").style.display="block";
			document.getElementById("TabTab03Con13").style.display="block";
			document.getElementById("font11").style.color="#666";
			document.getElementById("font12").style.color="#fff";
			document.getElementById("font13").style.color="#666";
			document.getElementById("TabTab03Con11").style.color="#666";
			document.getElementById("TabTab03Con12").style.color="#FF0000";
			document.getElementById("TabTab03Con13").style.color="#666";
			break;
			case 3:
			document.getElementById("TabTab03Con11").style.display="block";
			document.getElementById("TabTab03Con12").style.display="block";
			document.getElementById("TabTab03Con13").style.display="block";
			document.getElementById("font11").style.color="#666";
			document.getElementById("font12").style.color="#666";
			document.getElementById("font13").style.color="#fff";
			document.getElementById("TabTab03Con11").style.color="#666";
			document.getElementById("TabTab03Con12").style.color="#666";
			document.getElementById("TabTab03Con13").style.color="#FF0000";
			break;
		}
	}
	
	
	function setTab03Syn2 ( i )
	{
		selectTab03Syn2(i);
	}
	
	function selectTab03Syn2 ( i )
	{
		switch(i){
			case 1:
			document.getElementById("TabTab03Con21").style.display="block";
			document.getElementById("TabTab03Con22").style.display="block";
			document.getElementById("TabTab03Con23").style.display="block";
			document.getElementById("font21").style.color="#fff";
			document.getElementById("font22").style.color="#666";
			document.getElementById("font23").style.color="#666";
			document.getElementById("TabTab03Con21").style.color="#FF0000";
			document.getElementById("TabTab03Con22").style.color="#666";
			document.getElementById("TabTab03Con23").style.color="#666";
			break;
			case 2:
			document.getElementById("TabTab03Con21").style.display="block";
			document.getElementById("TabTab03Con22").style.display="block";
			document.getElementById("TabTab03Con23").style.display="block";
			document.getElementById("font21").style.color="#666";
			document.getElementById("font22").style.color="#fff";
			document.getElementById("font23").style.color="#666";
			document.getElementById("TabTab03Con21").style.color="#666";
			document.getElementById("TabTab03Con22").style.color="#FF0000";
			document.getElementById("TabTab03Con23").style.color="#666";
			break;
			case 3:
			document.getElementById("TabTab03Con21").style.display="block";
			document.getElementById("TabTab03Con22").style.display="block";
			document.getElementById("TabTab03Con23").style.display="block";
			document.getElementById("font21").style.color="#666";
			document.getElementById("font22").style.color="#666";
			document.getElementById("font23").style.color="#fff";
			document.getElementById("TabTab03Con21").style.color="#666";
			document.getElementById("TabTab03Con22").style.color="#666";
			document.getElementById("TabTab03Con23").style.color="#FF0000";
			break;
		}
	}


	function setTab03Syn3 ( i )
	{
		selectTab03Syn3(i);
	}
	
	function selectTab03Syn3 ( i )
	{
		switch(i){
			case 1:
			document.getElementById("TabTab03Con31").style.display="block";
			document.getElementById("TabTab03Con32").style.display="block";
			
			document.getElementById("font31").style.color="#fff";
			document.getElementById("font32").style.color="#666";
			
			document.getElementById("TabTab03Con31").style.color="#FF0000";
			document.getElementById("TabTab03Con32").style.color="#666";
			
			break;
			case 2:
			document.getElementById("TabTab03Con31").style.display="block";
			document.getElementById("TabTab03Con32").style.display="block";
			
			document.getElementById("font31").style.color="#666";
			document.getElementById("font32").style.color="#fff";
			
			document.getElementById("TabTab03Con31").style.color="#666";
			document.getElementById("TabTab03Con32").style.color="#FF0000";
			
			break;
			case 3:
			document.getElementById("TabTab03Con31").style.display="block";
			document.getElementById("TabTab03Con32").style.display="block";
			
			document.getElementById("font31").style.color="#666";
			document.getElementById("font32").style.color="#666";
			
			document.getElementById("TabTab03Con31").style.color="#666";
			document.getElementById("TabTab03Con32").style.color="#666";
			
			break;
		}
	}
	
	
	function setTab03Syn4 ( i )
	{
		selectTab03Syn4(i);
	}
	
	function selectTab03Syn4 ( i )
	{
		switch(i){
			case 1:
			document.getElementById("TabTab03Con41").style.display="block";
			document.getElementById("TabTab03Con42").style.display="block";
			document.getElementById("TabTab03Con43").style.display="block";
			document.getElementById("font41").style.color="#fff";
			document.getElementById("font42").style.color="#666";
			document.getElementById("font43").style.color="#666";
			document.getElementById("TabTab03Con41").style.color="#FF0000";
			document.getElementById("TabTab03Con42").style.color="#666";
			document.getElementById("TabTab03Con43").style.color="#666";
			break;
			case 2:
			document.getElementById("TabTab03Con41").style.display="block";
			document.getElementById("TabTab03Con42").style.display="block";
			document.getElementById("TabTab03Con43").style.display="block";
			document.getElementById("font41").style.color="#666";
			document.getElementById("font42").style.color="#fff";
			document.getElementById("font43").style.color="#666";
			document.getElementById("TabTab03Con41").style.color="#666";
			document.getElementById("TabTab03Con42").style.color="#FF0000";
			document.getElementById("TabTab03Con43").style.color="#666";
			break;
			case 3:
			document.getElementById("TabTab03Con41").style.display="block";
			document.getElementById("TabTab03Con42").style.display="block";
			document.getElementById("TabTab03Con43").style.display="block";
			document.getElementById("font41").style.color="#666";
			document.getElementById("font42").style.color="#666";
			document.getElementById("font43").style.color="#fff";
			document.getElementById("TabTab03Con41").style.color="#666";
			document.getElementById("TabTab03Con42").style.color="#666";
			document.getElementById("TabTab03Con43").style.color="#FF0000";
			break;
		}
	}


	function setTab03Syn5 ( i )
	{
		selectTab03Syn5(i);
	}
	
	function selectTab03Syn5 ( i )
	{
		switch(i){
			case 1:
			document.getElementById("TabTab03Con51").style.display="block";
			document.getElementById("TabTab03Con52").style.display="block";
			
			document.getElementById("font51").style.color="#fff";
			document.getElementById("font52").style.color="#666";
			
			document.getElementById("TabTab03Con51").style.color="#FF0000";
			document.getElementById("TabTab03Con52").style.color="#666";
			
			break;
			case 2:
			document.getElementById("TabTab03Con51").style.display="block";
			document.getElementById("TabTab03Con52").style.display="block";
			
			document.getElementById("font51").style.color="#666";
			document.getElementById("font52").style.color="#fff";
			
			document.getElementById("TabTab03Con51").style.color="#666";
			document.getElementById("TabTab03Con52").style.color="#FF0000";
			
			break;
			case 3:
			document.getElementById("TabTab03Con51").style.display="block";
			document.getElementById("TabTab03Con52").style.display="block";
			
			document.getElementById("font51").style.color="#666";
			document.getElementById("font52").style.color="#666";
			
			document.getElementById("TabTab03Con51").style.color="#666";
			document.getElementById("TabTab03Con52").style.color="#666";
			
			break;
		}
	}
