define(['app', 'js/my/myController', 'hbs!js/my/my'], function(Template) {
	var $ = Dom7;

	function render(params) {
		//将返回的容器html放在事件中
		$('.Test-page').html(Template());
	}

	return {
		render: render
	};
});