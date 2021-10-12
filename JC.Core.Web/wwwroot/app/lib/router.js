define(function() {
	var $ = Dom7;

	/**
	 * Init router, that handle page events
	 */
    function init() {
		console.log("测试");
		$(document).on('page:init', function (e) {
			var page = e.detail;
			/*console.log(e.detail);
			console.log(page.name);
			console.log(page.route.params);*/
			if(null!=page.name&&page.name!='main'){
				load(page.name, page.route.params);
			}
		});
    }

	/**
	 * Load (or reload) controller from js code (another controller) - call it's init function
	 * @param controllerName
	 * @param query
	 */
	function load(controllerName, query) {
		var strs=controllerName.split('-');
		var jsUrl="";
		if(strs.length==1){
			jsUrl='./js/' + controllerName + '/'+ controllerName + 'Controller'
		}else{
			jsUrl='./js/'+strs[0]+'/' + strs[1] + '/'+ strs[1] + 'Controller';
		}
		try{
			require([jsUrl], function(controller) {
				controller.init(query);
			});
		}catch(e){
			//TODO handle the exception
			alert(e.message);
			console.log(e.message);
		}
		
	}

	return {
        init: init,
		load: load
    };
});