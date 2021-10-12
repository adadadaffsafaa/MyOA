$(function($) {
	function openMune() {
		if ($('.ect-nav').is(":visible")) {
			$('.ect-nav').hide();
		} else {
			$('.ect-nav').show();
		}
	}
	var handler = function(e) {
		e.preventDefault();
	};
	if ($(".swiper-scroll").hasClass("swiper-scroll")) {
		var scorll_swiper = new Swiper('.swiper-scroll', {
			scrollbar: '.swiper-scrollbar',
			direction: 'vertical',
			slidesPerView: 'auto',
			mousewheelControl: true,
			freeMode: true
		});
	}

	function d_messages(m_text) {
		//弹出消息
		$(".div-messages").text(m_text);
		m_marginLeft = $(".div-messages").innerWidth() / 2;
		$(".div-messages").css("margin-left", -m_marginLeft);
		if (!$(".div-messages").hasClass()) {
			$(".div-messages").addClass("active");
		}
		setTimeout(function() {
			$(".div-messages").removeClass("active");
		}, 3000);
	}
	/*判断文本框是否有值显示隐藏清空按钮*/
	var input_texts = $(".j-input-text");
	var is_nulls = $(".j-text-all").find(".j-is-null");
	var is_yanjing = $(".j-text-all").find(".j-yanjing");
	input_texts.bind('focus', function() {
		is_nulls.removeClass('active');
		//$(this).parents(".j-text-all").addClass("active").siblings().removeClass("active");//开启后 文本框获得焦点即可改变下边框颜色
		if ($(this).val() != "") {
			$(this).siblings('.j-is-null').addClass('active');
		}
	});
	input_texts.bind('input', function() {
		if ($(this).val() == "") {
			$(this).siblings('.j-is-null').removeClass('active');
		} else {
			$(this).siblings('.j-is-null').addClass('active');
		}
	});

	/*点击清空标签文本框内容删*/
	is_nulls.click(function() {
		$(this).siblings(".j-input-text").val("");
		$(this).siblings(".j-input-text").focus();
	});

	/*点击弹出搜索层*/
	$(".j-search-input").click(function() {
		$("body").addClass("show-search-div");
		$(".search-div").css("z-index","999999");
		$('body,html').css({'height':'100%','overflow':'hidden'});
		//$('input[name="keywords"]').focus()
	});
	/*关闭搜索层*/
	$(".j-close-search").click(function() {
		$("body").removeClass("show-search-div");
		$('body,html').removeAttr("style");
	});
	
	
	/*点击弹出搜索层*/
	$(".j-search-input1").click(function() {
		$("body").addClass("show-add-div");
		$(".add-div").css("z-index","999999");
		$('body,html').css({'height':'100%','overflow':'hidden'});
		//$('input[name="keywords"]').focus()
	});
	/*关闭搜索层*/
	$(".j-close-search1").click(function() {
		$("body").removeClass("show-add-div");
		$('body,html').removeAttr("style");
	});
		
	


	/*时间选择弹出层*/
	$(".j-distribution-time-con").click(function() {
		document.addEventListener("touchmove", handler, false);
		$("body").addClass("show-time-div");
	});


		/*文本框获得焦点下拉*/
	$(".text-all-select .j-input-text").focus(function() {
		$(this).parents(".text-all-select").find(".text-all-select-div").show();
	});
	$(".text-all-select-div li").click(function() {

		text_select = $(this).text();
		$(this).parents(".text-all-select").find(".j-input-text").val(text_select);
		$(this).parents(".text-all-select").find(".text-all-select-div").hide();
		return false;
	});
	/*悬浮菜单点击显示*/
	$(".filter-menu-title").click(function() {
		$(".filter-menu").toggleClass("active");
	});
	/*页面向上滚动js*/
	var prevTop = 0,
		currTop = 0;
	$(window).scroll(function() {
		currTop = $(window).scrollTop();
		if (currTop < prevTop) { //判断小于则为向上滚动
			$(".filter-top,.filter-menu").fadeIn(300);
		} else {
			$(".filter-top,.filter-menu").fadeOut(300);
		}
		//prevTop = currTop; //IE下有BUG，所以用以下方式
		setTimeout(function() {
			prevTop = currTop
		}, 0);
	});

})

$(function() {
	$('#loading').hide();
})

